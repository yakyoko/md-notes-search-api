using Microsoft.EntityFrameworkCore;
using TechNotesSearch.API.Controllers;
using TechNotesSearch.API.Extensions;
using TechNotesSearch.API.Services;
using TechNotesSearch.Data.Infrastructure;
using TechNotesSearch.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<INoteRepository, NoteRepository>();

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
