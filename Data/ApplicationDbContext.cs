using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCNDD.Models;

namespace MVCNDD.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Cliente> Cliente { get; set; } = default!;
        public DbSet<Gestores> Gestores { get; set; } = default!;
        public DbSet<DocumentosDefinitivos> DocumentosDefinitivos { get; set; } = default!;
        public DbSet<DocumentosTemporarios> DocumentosTemporarios { get; set; } = default!;
        public DbSet<Empresa> Empresa { get; set; } = default!;
        public DbSet<TerceiroSetor> TerceiroSetor { get; set; } = default!;
    }
}
