namespace Core.Reports;

public sealed record OrderSummary(string Id, string CustomerId, decimal Total, string Status);