using Microsoft.EntityFrameworkCore;
using SmartTimeManagementAssistant.Model;

namespace SmartTimeManagementAssistant.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions <AppDbContext> options): base(options) { }

        public DbSet<TimeManagement> TimeManagements { get; set; }
    }
}
