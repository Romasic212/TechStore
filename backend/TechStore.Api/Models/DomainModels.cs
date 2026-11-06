namespace TechStore.Api.Models;

public sealed record Product(int Id, string Sku, string Name, string Category, string Manufacturer, decimal Price, int Stock, int MinStock, string Description, string? ImageUrl = null);
public sealed record Customer(int Id, string FullName, string Phone, string Email, string? Address = null);
public sealed record Supplier(int Id, string Name, string ContactPerson, string Phone, string Email, string Status);
public sealed record OrderItem(int ProductId, string ProductName, int Quantity, decimal UnitPrice) { public decimal Total => Quantity * UnitPrice; }
public sealed record Order(int Id, string Number, Customer Customer, IReadOnlyList<OrderItem> Items, string Status, DateTime CreatedAt) { public decimal Total => Items.Sum(item => item.Total); }
public sealed record StockMovement(int Id, int ProductId, string ProductName, string Type, int Quantity, DateTime CreatedAt, string Author, string Note = "");
public sealed record PurchaseItem(int ProductId, string ProductName, int Quantity, decimal UnitPrice) { public decimal Total => Quantity * UnitPrice; }
public sealed record Purchase(int Id, string Number, Supplier Supplier, IReadOnlyList<PurchaseItem> Items, string Status, DateTime ExpectedAt, DateTime CreatedAt) { public decimal Total => Items.Sum(item => item.Total); }
public sealed record UserAccount(int Id, string Login, string Name, string Role, string Status, DateTime LastLogin);
public sealed record AuditLog(int Id, DateTime CreatedAt, string Author, string Action, string Entity, string Details, string? OriginalAction = null, string? OriginalEntity = null, string? OriginalDetails = null, bool IsCorrected = false, string? CorrectedBy = null, DateTime? CorrectedAt = null);
public sealed record Notification(int Id, string Type, string Title, string Message, string Severity, DateTime CreatedAt, bool IsRead);
public sealed record DashboardSummary(decimal Revenue, int Orders, int Products, int LowStock, IReadOnlyList<MonthlyRevenue> RevenueByMonth, IReadOnlyList<CategoryStock> StockByCategory);
public sealed record MonthlyRevenue(string Month, decimal Value);
public sealed record CategoryStock(string Category, int Value);
public sealed record ReportLine(string Label, decimal Value, int Count);
public sealed record CreateOrderRequest(Customer Customer, IReadOnlyList<CreateOrderItemRequest> Items);
public sealed record CreateOrderItemRequest(int ProductId, int Quantity);
public sealed record ProductRequest(string Sku, string Name, string Category, string Manufacturer, decimal Price, int Stock, int MinStock, string Description);
public sealed record StockOperationRequest(int ProductId, int Quantity, string Author, string Note);
public sealed record CreatePurchaseRequest(int SupplierId, DateTime ExpectedAt, IReadOnlyList<CreatePurchaseItemRequest> Items);
public sealed record CreatePurchaseItemRequest(int ProductId, int Quantity, decimal UnitPrice);
public sealed record CustomerRequest(string FullName, string Phone, string Email, string? Address);
public sealed record LogCorrectionRequest(string Action, string Entity, string Details, string CorrectionNote);
public sealed record AuditActionCount(string Action, int Count);
public sealed record AuditEntityCount(string Entity, int Count);
public sealed record AuditGroup(string Entity, int Count, DateTime LastActivity, IReadOnlyList<AuditActionCount> Actions);
public sealed record AuditUserSummary(string Author, int Count, DateTime LastActivity, IReadOnlyList<AuditActionCount> Actions, IReadOnlyList<AuditEntityCount> Entities);
public sealed record AuditOverview(int Total, DateTime? LastActivity, IReadOnlyList<AuditGroup> Entities, IReadOnlyList<AuditUserSummary> Users);
