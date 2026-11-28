using Microsoft.EntityFrameworkCore;
using TechNotesSearch.API;
using TechNotesSearch.API.Extensions;
using TechNotesSearch.Data.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<NotesDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("notesdb"))
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapNotesEndpoints();

await app.Services.ApplyMigrationsAsync(app.Environment);

app.UseHttpsRedirection();

await app.RunAsync();
