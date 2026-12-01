namespace Core;

using Core.Domain;

public static class SampleData
{
    public static IReadOnlyList<Order> Orders() =>
    [
        Make("O-001", "CUST-10", true,  ("P-01", "Ноутбук Lenovo", 24500m, 1), ("P-02", "Мишка бездротова", 650.50m, 2)),
        Make("O-002", "CUST-20", true,  ("P-03", "Монітор 27", 8900m, 1)),
        Make("O-003", "CUST-30", false, ("P-04", "Клавіатура механічна", 2100m, 1), ("P-02", "Мишка бездротова", 650.50m, 1)),
        Make("O-004", "CUST-10", true,  ("P-05", "Навушники Bluetooth", 1850m, 2)),
        Make("O-005", "CUST-40", true,  ("P-06", "Веб-камера Full HD", 1450m, 1)),
        Make("O-006", "CUST-20", false, ("P-07", "Кабель USB-C", 250m, 4)),
        Make("O-007", "CUST-30", true,  ("P-08", "Павербанк 20000mAh", 1200m, 3)),
        Make("O-008", "CUST-50", true,  ("P-09", "Підставка під ноутбук", 780m, 1), ("P-10", "Флешка 128GB", 450m, 2)),
        Make("O-009", "CUST-10", false, ("P-11", "Колонки 2.0", 1300m, 1)),
        Make("O-010", "CUST-40", true,  ("P-12", "Ноутбук HP", 19800m, 1)),
        Make("O-011", "CUST-20", true,  ("P-13", "SSD 1TB", 2200m, 2), ("P-14", "HDD 2TB", 1700m, 1)),
        Make("O-012", "CUST-30", false, ("P-02", "Мишка бездротова", 650.50m, 1)),
        Make("O-013", "CUST-50", true,  ("P-15", "Принтер", 5400m, 1)),
        Make("O-014", "CUST-40", false, ("P-16", "Роутер", 1250m, 2)),
        Make("O-015", "CUST-10", true,  ("P-17", "Кабель HDMI", 180m, 5)),
        Make("O-016", "CUST-20", true,  ("P-18", "Смартфон", 14500m, 1)),
        Make("O-017", "CUST-60", false, ("P-10", "Флешка 128GB", 450m, 1)),
        Make("O-018", "CUST-30", true,  ("P-19", "Планшет", 11200m, 1), ("P-20", "Чохол", 350m, 1)),
    ];

    private static Order Make(string id, string customerId, bool confirm,
        params (string ProductId, string Name, decimal Price, int Quantity)[] lines)
    {
        var order = Order.Create(id, customerId);
        foreach (var l in lines)
            order.AddLine(l.ProductId, l.Name, l.Price, l.Quantity);
        if (confirm) order.Confirm();
        return order;
    }
}