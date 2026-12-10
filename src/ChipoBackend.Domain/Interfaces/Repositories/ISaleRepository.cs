using ChipoBackend.Domain.Entities.Sales;

namespace ChipoBackend.Domain.Interfaces.Repositories;

public interface ISaleRepository : IRepository<Sale>
{
    Task<Sale?> GetWithItemsAsync(Guid id, CancellationToken ct = default);
    Task<Sale?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<(IReadOnlyList<Sale> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize,
        Guid? customerId = null,
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        Guid? productId = null,
        string? paymentMethod = null,
        string? channel = null,
        decimal? minTotal = null,
        decimal? maxTotal = null,
        CancellationToken ct = default);
    Task<string> GenerateSaleNumberAsync(CancellationToken ct = default);
    Task<SalesSummaryData> GetSummaryAsync(DateTime from, DateTime to, CancellationToken ct = default);
    /// <summary>Ventas con sus ítems en un rango de fechas (para análisis de decants, etc.).</summary>
    Task<IReadOnlyList<Sale>> GetWithItemsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    /// <summary>Últimas N ventas con sus ítems (para prueba social pública), más recientes primero.</summary>
    Task<IReadOnlyList<Sale>> GetRecentWithItemsAsync(int take, CancellationToken ct = default);
}

public record SalesSummaryData(
    int TotalSales,
    decimal TotalRevenue,
    decimal TotalCost,
    decimal TotalProfit,
    decimal AverageTicket,
    List<(DateTime Date, decimal Revenue, int Count, decimal Profit)> ByDay,
    List<(Guid ProductId, string ProductName, int Quantity, decimal Revenue)> TopProducts,
    List<(Guid CustomerId, string CustomerName, int Orders, decimal Total)> TopCustomers
);
