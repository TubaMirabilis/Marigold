namespace Marigold;

public sealed record PlaceOrderRequest
{
    public required decimal Amount { get; init; }
    public required string AssetType { get; init; }
    public required string BuySell { get; init; }
    public bool ManualOrder { get; init; }
    public decimal? OrderPrice { get; init; }
    public required string OrderType { get; init; }
    public decimal? StopLimitPrice { get; init; }
    public required int Uic { get; init; }
}
