var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder
    .AddSqlServer("sqlServer")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var sqldb = sqlServer.AddDatabase("notesdb");

var api = builder
    .AddProject<Projects.TechNotesSearch_API>("api")
    .WithReference(sqldb)
    .WaitFor(sqldb);

var web = builder
    .AddProject<Projects.TechNotesSearch_Web>("blazor-web")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
