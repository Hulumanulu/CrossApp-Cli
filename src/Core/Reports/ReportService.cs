namespace Core.Reports;

using Core.Domain;

public static class ReportService
{
    private const string Confirmed = "Підтверджено";
    private const string Draft = "Чернетка";

    // 1) фільтр + сортування + проєкція в DTO
    public static IReadOnlyList<OrderSummary> ExpensiveOrders(IEnumerable<Order> source, decimal threshold) =>
        source.Where(o => o.TotalPrice > threshold)
              .OrderByDescending(o => o.TotalPrice).ThenBy(o => o.Id, StringComparer.Ordinal)
              .Select(o => new OrderSummary(o.Id, o.CustomerId, o.TotalPrice, StatusOf(o)))
              .ToList();

    // 2) топ-N клієнтів за сумою (другий ключ сортування для стабільного порядку)
    public static IReadOnlyList<CustomerTotal> TopCustomers(IEnumerable<Order> source, int n) =>
        source.GroupBy(o => o.CustomerId, StringComparer.OrdinalIgnoreCase)
              .Select(g => new CustomerTotal(g.Key, g.Count(), g.Sum(o => o.TotalPrice)))
              .OrderByDescending(c => c.Total).ThenBy(c => c.CustomerId, StringComparer.Ordinal)
              .Take(n)
              .ToList();

    // 3) групування за статусом з підрахунком і сумою
    public static IReadOnlyList<GroupSummary> ByStatus(IEnumerable<Order> source) =>
        source.GroupBy(o => StatusOf(o), StringComparer.OrdinalIgnoreCase)
              .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(o => o.TotalPrice)))
              .OrderByDescending(s => s.Total).ThenBy(s => s.Key, StringComparer.Ordinal)
              .ToList();

    // 4) агрегати з обробкою порожньої послідовності
    public static (int Count, decimal Total, decimal Average, decimal Max) Totals(IEnumerable<Order> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0m, 0m, 0m)
            : (list.Count, list.Sum(o => o.TotalPrice),
               list.Average(o => o.TotalPrice), list.Max(o => o.TotalPrice));
    }

    private static string StatusOf(Order o) => o.IsConfirmed ? Confirmed : Draft;
}