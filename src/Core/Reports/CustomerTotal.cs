namespace Core.Reports;

public sealed record CustomerTotal(string CustomerId, int OrdersCount, decimal Total);