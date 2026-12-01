using Core.Domain;

static class DeferredDemo
{
    public static void Run(IEnumerable<Order> orders)
    {
        var source = orders.ToList();                      // локальний список
        var query = source.Where(o => o.TotalPrice > 5000m);   // запит побудовано, не виконано
        Console.WriteLine($"Замовлень дорожче 5000 до змін: {query.Count()}");

        var extra = Order.Create("TMP-1", "CUST-TMP");
        extra.AddLine("P-TMP", "Сервер", 9000m, 1);
        source.Add(extra);
        Console.WriteLine($"Замовлень дорожче 5000 після змін: {query.Count()}");   // число інше

        var snapshot = query.ToList();                     // результат зафіксовано
        source.Clear();
        Console.WriteLine($"У знімку лишилось: {snapshot.Count}");   // не змінюється
    }
}