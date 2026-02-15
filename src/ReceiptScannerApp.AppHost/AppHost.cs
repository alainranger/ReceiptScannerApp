var builder = DistributedApplication.CreateBuilder(args);

var ollama = builder.AddOllama("ollama")
    .WithDataVolume()
    .AddModel("llama3.2-vision:latest");


var apiService = builder.AddProject<Projects.ReceiptScannerApp_ApiService>("apiservice")
    .WithReference(ollama)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.ReceiptScannerApp_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
