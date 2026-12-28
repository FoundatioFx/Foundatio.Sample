var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("Redis")
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddDotnetProject("web", "../Samples.Web/Samples.Web.csproj")
    .WithReference(redis)
    .WaitFor(redis)
    .WithEnvironment("RunJobsInProcess", "false")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

builder.AddDotnetProject("jobs", "../Samples.Jobs/Samples.Jobs.csproj")
    .WithReference(redis)
    .WaitFor(redis)
    .WithReplicas(3);

builder.Build().Run();
