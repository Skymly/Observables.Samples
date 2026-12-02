using Observables.Samples.Sse.Reactive.Demos;

Console.WriteLine("Observables.Samples.Sse.Reactive - declarative Server-Sent Events proxy (IObservable)");
Console.WriteLine(Observables.Samples.Sse.Reactive.SampleMetadata.Describe());
Console.WriteLine();

await RecoveryDemo.RunAsync();

Console.WriteLine();
Console.WriteLine("Done.");
