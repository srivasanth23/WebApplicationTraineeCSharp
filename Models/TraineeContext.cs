using Microsoft.EntityFrameworkCore;

namespace WebApplicationTrainee.Models
{
    public class TraineeContext : DbContext
    {
        public TraineeContext()
        {

        }

        public TraineeContext(DbContextOptions<TraineeContext> options) : base(options) { }

        public DbSet<Trainee> Trainee { get; set; } = null!;

        static string connectionString = @"Data Source=IBM-6WN3SB4\SQLEXPRESS;Initial Catalog=TraineeDB;TrustServerCertificate= True; Integrated Security=True;";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //if (!optionsBuilder.IsConfigured)
            //{
                base.OnConfiguring(optionsBuilder);
                optionsBuilder.UseSqlServer(connectionString);
            //}
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Trainee>().ToTable("Trainees");
        //    base.OnModelCreating(modelBuilder);
        //}
    }
}
