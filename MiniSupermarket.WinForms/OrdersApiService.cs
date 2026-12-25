using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    internal static class OrdersApiService
    {
        public static async Task<List<OrderSummaryDto>> GetOrdersAsync()
        {
            return await ApiClientService.GetFromJsonAsync<List<OrderSummaryDto>>("orders") ?? new List<OrderSummaryDto>();
        }

        public static async Task<List<OrderDetailDto>> GetOrderDetailsAsync(int orderId)
        {
            return await ApiClientService.GetFromJsonAsync<List<OrderDetailDto>>($"orders/{orderId}/details") ?? new List<OrderDetailDto>();
        }
    }

    internal sealed record OrderSummaryDto(
        int OrderId,
        DateTime OrderDate,
        decimal TotalAmount,
        string Status,
        string? CustomerName,
        string? CustomerPhone,
        string? CashierName)
    {
        public string DisplayText => $"#{OrderId} - {OrderDate:g} - {CustomerName}";
    }

    internal sealed record OrderDetailDto(
        int OrderDetailId,
        int ProductId,
        string Barcode,
        string ProductName,
        int Quantity,
        decimal UnitPrice,
        decimal LineTotal);
}
