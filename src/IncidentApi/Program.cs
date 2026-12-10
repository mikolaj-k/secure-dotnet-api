using IncidentApi.Data;
using IncidentApi.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<IncidentsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IncidentsDb"))
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapGet("/incidents", async (IncidentsDbContext db, CancellationToken cancellationToken) =>
    await db.Incidents.Include(incident => incident.Attachments).ToListAsync(cancellationToken)
);

app.MapGet("/incidents/{id}", async (int id, IncidentsDbContext db, CancellationToken cancellationToken) =>
    await db.Incidents.Include(incident => incident.Attachments)
        .FirstOrDefaultAsync(incident => incident.Id == id, cancellationToken) is Incident incident
        ? Results.Ok(incident)
        : Results.NotFound()
);

app.MapPost("/incidents", async (Incident incident, IncidentsDbContext db) =>
{
    db.Incidents.Add(incident);
    await db.SaveChangesAsync();
    return Results.Created($"/incidents/{incident.Id}", incident);
});

app.MapPut("/incidents/{id}", async (int id, Incident updatedIncident, IncidentsDbContext db) =>
{
    var incident = await db.Incidents.FindAsync(id);
    if (incident is null) return Results.NotFound();

    incident.Title = updatedIncident.Title;
    incident.Description = updatedIncident.Description;
    incident.Status = updatedIncident.Status;
    incident.Severity = updatedIncident.Severity;
    incident.AssigneeId = updatedIncident.AssigneeId;
    incident.Attachments = updatedIncident.Attachments;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/incidents/{id}", async (int id, IncidentsDbContext db) =>
{
    var incident = await db.Incidents.FindAsync(id);
    if (incident is null) return Results.NotFound();

    db.Incidents.Remove(incident);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.UseHttpsRedirection();
app.Run();
