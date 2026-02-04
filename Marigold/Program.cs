using Marigold;
using Spectre.Console.Cli;

var app = new CommandApp();
app.Configure(config =>
{
    config.AddCommand<PlaceOrderCommand>("place-order")
        .WithDescription("Places a trade order via the Saxo Bank OpenAPI.");
});
await app.RunAsync(args);
