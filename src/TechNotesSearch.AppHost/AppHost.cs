var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");
var postgresdb = postgres.AddDatabase("notesdb");

var api = builder.AddProject<Projects.TechNotesSearch_API>("api")
    .WithReference(postgresdb);

builder.Build().Run();
