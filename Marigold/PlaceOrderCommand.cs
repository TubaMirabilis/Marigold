using System.ComponentModel;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Marigold;

[Description("Places a trade order through the Saxo Bank OpenAPI.")]
public sealed class PlaceOrderCommand : AsyncCommand<PlaceOrderCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("-a|--amount <AMOUNT>")]
        [Description("The amount of the asset to trade.")]
        public decimal Amount { get; set; }
        [CommandOption("-t|--asset-type <ASSET_TYPE>")]
        [Description("The type of asset to trade (e.g., Stock, Bond).")]
        public AssetType AssetType { get; set; }
        [CommandOption("-d|--buy-sell <BUY_SELL>")]
        [Description("Indicates whether to buy or sell the asset.")]
        public OrderDirection BuySell { get; set; }
        [CommandOption("-p|--order-price <ORDER_PRICE>")]
        [Description("The price at which to place the order. Not required for market orders.")]
        public decimal? OrderPrice { get; set; }
        [CommandOption("-o|--order-type <ORDER_TYPE>")]
        [Description("The type of order to place (e.g., Market, Limit).")]
        public PlaceableOrderType OrderType { get; set; }
        [CommandOption("-s|--stop-limit-price <STOP_LIMIT_PRICE>")]
        [Description("The stop limit price for stop limit orders.")]
        public decimal? StopLimitPrice { get; set; }
        [CommandOption("-u|--uic <UIC>")]
        [Description("The Universal Instrument Code (UIC) of the asset to trade.")]
        public int Uic { get; set; }
    }
    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (settings.Amount <= 0)
        {
            AnsiConsole.MarkupLine("[bold red]Error:[/] Amount must be greater than zero.");
            return 1;
        }
        if (settings.Uic <= 0)
        {
            AnsiConsole.MarkupLine("[bold red]Error:[/] UIC must be a positive integer.");
            return 1;
        }
        var token = Environment.GetEnvironmentVariable("MG_SaxoToken");
        if (string.IsNullOrWhiteSpace(token))
        {
            AnsiConsole.MarkupLine("[bold red]Error:[/] Saxo Bank API token not found. Please set the MG_SaxoToken environment variable.");
            return 1;
        }
        using var client = new HttpClient
        {
            BaseAddress = new Uri("https://gateway.saxobank.com/sim/openapi"),
            DefaultRequestHeaders =
            {
                Authorization = new AuthenticationHeaderValue("Bearer", token)
            }
        };
        var orderRequest = new PlaceOrderRequest
        {
            Uic = settings.Uic,
            AssetType = settings.AssetType.ToString(),
            Amount = settings.Amount,
            BuySell = settings.BuySell.ToString(),
            OrderType = settings.OrderType.ToString(),
            OrderPrice = settings.OrderPrice,
            StopLimitPrice = settings.StopLimitPrice,
            ManualOrder = true
        };
        var response = await client.PostAsJsonAsync("/trade/v2/orders", orderRequest, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var errorResponse = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
            var errorMessage = errorResponse?.RootElement.GetProperty("Message").GetString();
            AnsiConsole.MarkupLine($"[bold red]Error placing order:[/] {errorMessage}");
            return 1;
        }
        var jsonResponse = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
        var orderId = jsonResponse?.RootElement.GetProperty("OrderId").GetString();
        AnsiConsole.MarkupLine($"[bold green]Order placed successfully![/] Order ID: {orderId}");
        return 0;
    }
}
