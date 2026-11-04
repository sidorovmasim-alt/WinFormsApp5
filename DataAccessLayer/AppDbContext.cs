using ClassLibrary1;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1;

namespace DataAccessLayer
{
    public class AppDbContext: DbContext
    {
        public DbSet<Spacecraft> Spacecrafts => Set<Spacecraft>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
