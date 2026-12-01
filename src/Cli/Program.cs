using Core;
using Core.Abstractions;
using Core.Reports;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = System.Text.Encoding.UTF8;

bool useFile = args.Contains("--file");
string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "orders.json");

IOrderStore store = useFile
    ? new FileOrderStore(dataPath)
    : new InMemoryOrderStore(SampleData.Orders());

var service = new OrderService(store);
Console.WriteLine($"Сховище: {store.GetType().Name}\n");

var items = service.All();
var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "report-top";

switch (command)
{
    case "report-top":
        foreach (var c in ReportService.TopCustomers(items, 5))
            Console.WriteLine($" {c.CustomerId,-10} замовлень: {c.OrdersCount,3} сумарно: {c.Total,10:F2} грн");
        break;
    case "report-expensive":
        PrintOrders(ReportService.ExpensiveOrders(items, 5000m));
        break;
    case "report-groups":
        foreach (var g in ReportService.ByStatus(items))
            Console.WriteLine($" {g.Key,-14} замовлень: {g.Count,3} сумарно: {g.Total,10:F2} грн");
        break;
    case "report-sum":
        var t = ReportService.Totals(items);
        Console.WriteLine($" замовлень {t.Count}, всього {t.Total:F2} грн, середній чек {t.Average:F2} грн, макс {t.Max:F2} грн");
        break;
    case "demo-lazy":
        DeferredDemo.Run(items);
        break;
    default:
        Console.WriteLine("report-top | report-expensive | report-groups | report-sum | demo-lazy");
        break;
}

static void PrintOrders(IReadOnlyList<OrderSummary> lines)
{
    foreach (var l in lines)
        Console.WriteLine($" {l.Id,-8} {l.CustomerId,-10} {l.Total,10:F2} грн  {l.Status}");
}