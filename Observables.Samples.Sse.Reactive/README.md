# Observables.Samples.Sse.Reactive

Console sample for **`Observables.Sse.Reactive`** — declarative `[Sse]` interface proxies returning `IObservable<T>`.

## What it demonstrates

- `[SseEvent("price")]` named events and the default `[SseEvent]` (`message`) on `IPriceFeedReactive`
- Typed payload deserialization (`PriceTick`) and raw `string` passthrough
- Automatic reconnection with a server-supplied retry delay and a custom request header
- The in-process HTTP handler serves one price per request. After the first response closes, the generated proxy sends `Last-Event-ID: first` and receives the second price. The next request carries `second` and receives HTTP 204, completing the subscription.

## Run

```powershell
dotnet run --project Observables.Samples.Sse.Reactive
```

With a sibling Observables clone:

```powershell
dotnet run --project Observables.Samples.Sse.Reactive -p:UseLocalObservables=true
```

## Use a live feed

Replace `new HttpClient(new ResumingPriceFeed())` with your application's HTTP client and set the endpoint URI. The sample collects values until the server returns HTTP 204. For a continuously running feed, subscribe to `Prices` and dispose the subscription when you are finished. Setting `ShareConnection = true` lets concurrent subscriptions on the same connection instance share the HTTP stream.
