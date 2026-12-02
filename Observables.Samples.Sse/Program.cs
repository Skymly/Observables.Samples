using Observables.Samples.Sse.Demos;

Console.WriteLine("Observables.Samples.Sse - declarative Server-Sent Events proxy (R3)");
Console.WriteLine(Observables.Samples.Sse.SampleMetadata.Describe());
Console.WriteLine();

await RecoveryDemo.RunAsync();

Console.WriteLine();
Console.WriteLine("Done.");
