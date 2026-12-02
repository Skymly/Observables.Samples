using System.Net;
using System.Text;

namespace Observables.Samples.Sse.Demos;

// The sample server closes each response. The next request selects the next price by event ID.
internal sealed class ResumingPriceFeed : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var cursor = request.Headers.TryGetValues("Last-Event-ID", out var values) ? values.Single() : null;
        Console.WriteLine($"GET {request.RequestUri!.AbsolutePath}, Last-Event-ID = {cursor ?? "(initial request)"}");
        var response = cursor switch
        {
            null => Price("first", 100),
            "first" => Price("second", 101),
            "second" => new HttpResponseMessage(HttpStatusCode.NoContent),
            _ => throw new InvalidOperationException($"Unknown price cursor: {cursor}"),
        };
        return Task.FromResult(response);
    }

    static HttpResponseMessage Price(string id, int price) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(
            $"retry: 10\nid: {id}\nevent: price\ndata: {{\"symbol\":\"ABC\",\"price\":{price}}}\n\n",
            Encoding.UTF8, "text/event-stream"),
    };
}
