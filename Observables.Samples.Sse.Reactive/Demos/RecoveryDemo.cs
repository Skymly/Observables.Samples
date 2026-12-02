using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using Observables.Samples.Sse.Demos;
using Observables.Samples.Sse.Reactive.Api;
using Observables.Sse;

namespace Observables.Samples.Sse.Reactive.Demos;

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
        var feed = SseService.For<IPriceFeedReactive>(connection);
        var ticks = await feed.Prices.ToArray().ToTask(timeout.Token);
        foreach (var tick in ticks)
        {
            Console.WriteLine($"{tick.Symbol} {tick.Price}");
        }
    }
}
