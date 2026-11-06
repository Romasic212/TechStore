using TechStore.Api.Models;

namespace TechStore.Api.Services;

public sealed class StoreService
{
    private readonly object _sync = new();
    private readonly List<Product> _products =
    [
        new(1, "CPU-R7-7800X3D", "AMD Ryzen 7 7800X3D", "Процессоры", "AMD", 38990, 14, 5, "8 ядер, AM5, 4.2 ГГц"),
        new(2, "GPU-RTX-4070S", "GeForce RTX 4070 SUPER", "Видеокарты", "ASUS", 74990, 6, 3, "12 ГБ GDDR6X, PCI Express 4.0"),
        new(3, "RAM-DDR5-32", "Оперативная память 32 ГБ DDR5", "Оперативная память", "Kingston", 11990, 28, 8, "2×16 ГБ, 6000 МГц"),
        new(4, "SSD-NVME-1TB", "SSD NVMe 1 ТБ", "Накопители", "Samsung", 8990, 3, 5, "PCIe 4.0, до 7000 МБ/с"),
        new(5, "MB-B650-TOMAHAWK", "Материнская плата B650", "Материнские платы", "MSI", 21990, 9, 4, "AM5, DDR5, Wi-Fi 6E"),
        new(6, "PI-RPI5-8GB", "Raspberry Pi 5 8 ГБ", "Одноплатные компьютеры", "Raspberry Pi", 12990, 11, 4, "ARM Cortex-A76, USB 3.0")
    ];
    private readonly List<Order> _orders = [];
    private readonly List<StockMovement> _movements = [];
    private readonly List<Supplier> _suppliers =
    [
        new(1, "ООО «Комплект-Сервис»", "Иван Петров", "+7 495 123-45-67", "sales@komplekt.ru", "Активен"),
        new(2, "АО «ГигаПоставка»", "Мария Соколова", "+7 812 555-10-20", "manager@giga.ru", "Активен"),
        new(3, "Raspberry Pi Distribution", "Alex Morgan", "+44 20 5555 9000", "orders@rpi.example", "На проверке")
    ];
    private readonly List<Purchase> _purchases = [];
    private readonly List<Customer> _customers =
    [
        new(1, "Розничный покупатель", "+7 900 000-00-00", "buyer@example.com"),
        new(2, "Алексей Смирнов", "+7 911 222-33-44", "asmirnov@example.com", "Москва, ул. Лесная, 10")
    ];
    private readonly List<AuditLog> _logs = [];
    private int _nextProductId = 7, _nextOrderId = 1001, _nextMovementId = 1, _nextPurchaseId = 1, _nextCustomerId = 3, _nextLogId = 1;

    public IReadOnlyList<Product> SearchProducts(string? query, string? category, bool? lowStock)
    {
        lock (_sync)
        {
            IEnumerable<Product> result = _products;
            if (!string.IsNullOrWhiteSpace(query)) result = result.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || p.Sku.Contains(query, StringComparison.OrdinalIgnoreCase) || p.Manufacturer.Contains(query, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(category)) result = result.Where(p => p.Category == category);
            if (lowStock == true) result = result.Where(p => p.Stock <= p.MinStock);
            return result.OrderBy(p => p.Name).ToList();
        }
    }

    public IReadOnlyList<string> Categories => _products.Select(p => p.Category).Distinct().OrderBy(x => x).ToList();
    public IReadOnlyList<Order> Orders { get { lock (_sync) return _orders.OrderByDescending(x => x.CreatedAt).ToList(); } }
    public IReadOnlyList<StockMovement> Movements { get { lock (_sync) return _movements.OrderByDescending(x => x.CreatedAt).ToList(); } }
    public IReadOnlyList<Supplier> Suppliers { get { lock (_sync) return _suppliers.ToList(); } }
    public IReadOnlyList<Purchase> Purchases { get { lock (_sync) return _purchases.OrderByDescending(x => x.CreatedAt).ToList(); } }
    public IReadOnlyList<Customer> Customers { get { lock (_sync) return _customers.ToList(); } }
    public IReadOnlyList<AuditLog> Logs { get { lock (_sync) return _logs.OrderByDescending(x => x.CreatedAt).ToList(); } }
    public IReadOnlyList<UserAccount> Users => [new(1, "admin", "Администратор", "ADMIN", "Активен", DateTime.UtcNow), new(2, "sales", "Продавец", "SALES", "Активен", DateTime.UtcNow), new(3, "warehouse", "Склад", "WAREHOUSE", "Активен", DateTime.UtcNow), new(4, "procurement", "Закупки", "PROCUREMENT", "Активен", DateTime.UtcNow), new(5, "manager", "Руководитель", "MANAGER", "Активен", DateTime.UtcNow)];

    public Product CreateProduct(ProductRequest request) { lock (_sync) { var product = new Product(_nextProductId++, request.Sku, request.Name, request.Category, request.Manufacturer, request.Price, request.Stock, request.MinStock, request.Description); _products.Add(product); Audit("Создание", "Товар", product.Name, "admin"); return product; } }
    public Product UpdateProduct(int id, ProductRequest request) { lock (_sync) { var index = _products.FindIndex(x => x.Id == id); if (index < 0) throw new InvalidOperationException("Товар не найден."); var product = new Product(id, request.Sku, request.Name, request.Category, request.Manufacturer, request.Price, request.Stock, request.MinStock, request.Description); _products[index] = product; Audit("Изменение", "Товар", product.Name, "admin"); return product; } }
    public void DeleteProduct(int id) { lock (_sync) { var product = _products.FirstOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Товар не найден."); _products.Remove(product); Audit("Удаление", "Товар", product.Name, "admin"); } }

    public Order CreateOrder(CreateOrderRequest request)
    {
        lock (_sync)
        {
            var items = new List<OrderItem>();
            foreach (var line in request.Items) { var product = _products.FirstOrDefault(p => p.Id == line.ProductId) ?? throw new InvalidOperationException($"Товар с идентификатором {line.ProductId} не найден."); if (line.Quantity <= 0 || product.Stock < line.Quantity) throw new InvalidOperationException($"Недостаточно товара: {product.Name}."); items.Add(new OrderItem(product.Id, product.Name, line.Quantity, product.Price)); }
            var order = new Order(_nextOrderId++, $"TS-{DateTime.UtcNow:yyyyMMdd}-{_nextOrderId}", request.Customer, items, "Новый", DateTime.UtcNow); _orders.Add(order);
            foreach (var item in items) ChangeStock(item.ProductId, -item.Quantity, "Резерв", "sales-demo", $"Заказ {order.Number}"); Audit("Создание", "Заказ", order.Number, "sales-demo"); return order;
        }
    }
    public Order UpdateOrderStatus(int id, string status) { lock (_sync) { var index = _orders.FindIndex(x => x.Id == id); if (index < 0) throw new InvalidOperationException("Заказ не найден."); _orders[index] = _orders[index] with { Status = status }; Audit("Изменение статуса", "Заказ", _orders[index].Number, "admin"); return _orders[index]; } }

    public StockMovement ChangeStock(int productId, int quantity, string type, string author, string note)
    {
        var index = _products.FindIndex(p => p.Id == productId); if (index < 0) throw new InvalidOperationException("Товар не найден."); var product = _products[index]; if (product.Stock + quantity < 0) throw new InvalidOperationException("Операция превышает доступный остаток."); _products[index] = product with { Stock = product.Stock + quantity }; var movement = new StockMovement(_nextMovementId++, productId, product.Name, type, quantity, DateTime.UtcNow, author, note); _movements.Add(movement); Audit(type, "Склад", product.Name, author); return movement;
    }
    public Purchase CreatePurchase(CreatePurchaseRequest request)
    {
        lock (_sync) { var supplier = _suppliers.FirstOrDefault(x => x.Id == request.SupplierId) ?? throw new InvalidOperationException("Поставщик не найден."); var items = request.Items.Select(x => { var p = _products.FirstOrDefault(y => y.Id == x.ProductId) ?? throw new InvalidOperationException("Товар не найден."); return new PurchaseItem(p.Id, p.Name, x.Quantity, x.UnitPrice); }).ToList(); var purchase = new Purchase(_nextPurchaseId++, $"PO-{DateTime.UtcNow:yyyyMMdd}-{_nextPurchaseId}", supplier, items, "Ожидается", request.ExpectedAt, DateTime.UtcNow); _purchases.Add(purchase); Audit("Создание", "Закупка", purchase.Number, "procurement"); return purchase; }
    }
    public Purchase ReceivePurchase(int id) { lock (_sync) { var index = _purchases.FindIndex(x => x.Id == id); if (index < 0) throw new InvalidOperationException("Закупка не найдена."); var purchase = _purchases[index]; if (purchase.Status != "Получена") foreach (var item in purchase.Items) ChangeStock(item.ProductId, item.Quantity, "Поступление", "warehouse", $"Закупка {purchase.Number}"); _purchases[index] = purchase with { Status = "Получена" }; Audit("Получение", "Закупка", purchase.Number, "warehouse"); return _purchases[index]; } }
    public Customer CreateCustomer(CustomerRequest request) { lock (_sync) { var customer = new Customer(_nextCustomerId++, request.FullName, request.Phone, request.Email, request.Address); _customers.Add(customer); Audit("Создание", "Клиент", customer.FullName, "sales"); return customer; } }

    public DashboardSummary GetSummary() { lock (_sync) { var revenue = _orders.Sum(o => o.Total); var monthly = Enumerable.Range(0, 6).Select(i => new MonthlyRevenue(DateTime.UtcNow.AddMonths(-5 + i).ToString("MMM"), i == 5 ? revenue : 0)).ToList(); var categories = _products.GroupBy(p => p.Category).Select(g => new CategoryStock(g.Key, g.Sum(p => p.Stock))).ToList(); return new DashboardSummary(revenue, _orders.Count, _products.Count, _products.Count(p => p.Stock <= p.MinStock), monthly, categories); } }
    public IReadOnlyList<Notification> Notifications => _products.Where(p => p.Stock <= p.MinStock).Select((p, i) => new Notification(i + 1, "stock", "Низкий остаток", $"{p.Name}: осталось {p.Stock} шт.", "warning", DateTime.UtcNow, false)).Concat(_purchases.Where(p => p.Status == "Ожидается").Select((p, i) => new Notification(100 + i, "purchase", "Ожидается поставка", $"{p.Number} от {p.Supplier.Name}", "info", p.ExpectedAt, false))).ToList();
    public IReadOnlyList<ReportLine> SalesReport() => _orders.GroupBy(x => x.Status).Select(x => new ReportLine(x.Key, x.Sum(o => o.Total), x.Count())).ToList();
    public IReadOnlyList<ReportLine> StockReport() => _products.GroupBy(x => x.Category).Select(x => new ReportLine(x.Key, x.Sum(p => p.Stock * p.Price), x.Sum(p => p.Stock))).ToList();
    public IReadOnlyList<ReportLine> PurchaseReport() => _purchases.GroupBy(x => x.Status).Select(x => new ReportLine(x.Key, x.Sum(p => p.Total), x.Count())).ToList();

    public IReadOnlyList<AuditLog> QueryLogs(string? author, string? entity, string? action, DateTime? from, DateTime? to)
    {
        lock (_sync)
        {
            IEnumerable<AuditLog> result = _logs;
            if (!string.IsNullOrWhiteSpace(author)) result = result.Where(x => x.Author.Equals(author, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(entity)) result = result.Where(x => x.Entity.Equals(entity, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(action)) result = result.Where(x => x.Action.Equals(action, StringComparison.OrdinalIgnoreCase));
            if (from.HasValue) result = result.Where(x => x.CreatedAt >= from.Value.ToUniversalTime());
            if (to.HasValue) result = result.Where(x => x.CreatedAt <= to.Value.ToUniversalTime().AddDays(1).AddTicks(-1));
            return result.OrderByDescending(x => x.CreatedAt).ToList();
        }
    }

    public AuditOverview GetAuditOverview(string? author, string? entity, string? action, DateTime? from, DateTime? to)
    {
        var logs = QueryLogs(author, entity, action, from, to);
        var entities = logs.GroupBy(x => x.Entity).OrderByDescending(x => x.Count()).Select(x => new AuditGroup(x.Key, x.Count(), x.Max(v => v.CreatedAt), x.GroupBy(v => v.Action).OrderByDescending(v => v.Count()).Select(v => new AuditActionCount(v.Key, v.Count())).ToList())).ToList();
        var users = logs.GroupBy(x => x.Author).OrderByDescending(x => x.Count()).Select(x => new AuditUserSummary(x.Key, x.Count(), x.Max(v => v.CreatedAt), x.GroupBy(v => v.Action).OrderByDescending(v => v.Count()).Select(v => new AuditActionCount(v.Key, v.Count())).ToList(), x.GroupBy(v => v.Entity).OrderByDescending(v => v.Count()).Select(v => new AuditEntityCount(v.Key, v.Count())).ToList())).ToList();
        return new AuditOverview(logs.Count, logs.Count == 0 ? null : logs.Max(x => x.CreatedAt), entities, users);
    }

    public AuditLog CorrectLog(int id, LogCorrectionRequest request)
    {
        lock (_sync)
        {
            var index = _logs.FindIndex(x => x.Id == id);
            if (index < 0) throw new InvalidOperationException("Запись журнала не найдена.");
            var current = _logs[index];
            _logs[index] = current with
            {
                Action = request.Action,
                Entity = request.Entity,
                Details = request.Details + (string.IsNullOrWhiteSpace(request.CorrectionNote) ? "" : $" [Корректировка: {request.CorrectionNote}]"),
                OriginalAction = current.OriginalAction ?? current.Action,
                OriginalEntity = current.OriginalEntity ?? current.Entity,
                OriginalDetails = current.OriginalDetails ?? current.Details,
                IsCorrected = true,
                CorrectedBy = "admin",
                CorrectedAt = DateTime.UtcNow
            };
            Audit("Корректировка", "Журнал действий", $"Запись #{id}: {request.CorrectionNote}", "admin");
            return _logs[index];
        }
    }

    private void Audit(string action, string entity, string details, string author)
        => _logs.Add(new AuditLog(_nextLogId++, DateTime.UtcNow, author, action, entity, details, action, entity, details));
}
