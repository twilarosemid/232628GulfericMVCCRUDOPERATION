using System.Data.Entity;

namespace _232628GulfericMVCCRUDOPERATION.Models
{
    public class _232628GulfericDBContext : DbContext
    {
        public _232628GulfericDBContext()
            : base("name=232628GulfericDBContext")
        {
        }

        public DbSet<_232628GulfericSTUDENTMODEL> Students { get; set; }
        public DbSet<_232628GulfericCOURSEMODEL> Courses { get; set; }
        public DbSet<_232628GulfericUSERMODEL> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Disable initializer
            Database.SetInitializer<_232628GulfericDBContext>(null);
        }
    }
}