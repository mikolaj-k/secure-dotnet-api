using IncidentApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace IncidentApi.Data
{
    public class IncidentsDbContext(DbContextOptions<IncidentsDbContext> options) : DbContext(options)
    {
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
    }
}
