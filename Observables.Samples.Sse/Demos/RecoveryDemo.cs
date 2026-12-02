using R3;
using Observables.Samples.Sse.Api;
using Observables.Sse;

namespace Observables.Samples.Sse.Demos;

internal static class RecoveryDemo
{
    public static async Task RunAsync()
    {
        using var http = new HttpClient(new ResumingPriceFeed());
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var connection = new SseConnection(http, new Uri("https://prices.example/stream"), new SseConnectionOptions
        {
            AutoReconnect = true,
            ShareConnection = true,
            RequestHeaders = new Dictionary<string, string> { ["X-Feed"] = "prices" },
        });
        var feed = SseService.For<IPriceFeed>(connection);
        var ticks = await feed.Prices.ToArrayAsync(timeout.Token);
        foreach (var tick in ticks)
        {
            Console.WriteLine($"{tick.Symbol} {tick.Price}");
        }
    }
}
