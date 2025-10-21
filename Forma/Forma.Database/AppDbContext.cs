using Forma.Database.Entities;

namespace Forma.Database;

public class AppDbContext : DbContext
{
    public DbSet<WorkoutEntity> Workouts { get; set; }
    public DbSet<ExerciseEntity> Exercises { get; set; }
    public DbSet<WorkoutExerciseEntity> WorkoutExercises { get; set; }
    public DbSet<ExerciseTypeEntity> ExerciseTypes { get; set; }
    public DbSet<ExerciseSetEntity> ExerciseSets { get; set; }
    public DbSet<ExerciseLogEntity> ExerciseLogs { get; set; }
    public DbSet<WorkoutSessionEntity> WorkoutSessions { get; set; }

    public AppDbContext() : base()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=FormaDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<WorkoutEntity>()
            .HasMany(w => w.WorkoutExercises)
            .WithOne(e => e.Workout)
            .HasForeignKey(e => e.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<WorkoutEntity>()
            .HasMany(w => w.WorkoutSessions)
            .WithOne(ws => ws.Workout)
            .HasForeignKey(ws => ws.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<ExerciseEntity>()
            .HasMany(e => e.WorkoutExercises)
            .WithOne(s => s.Exercise)
            .HasForeignKey(s => s.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ExerciseEntity>()
            .HasOne(e => e.ExerciseType)
            .WithMany(et => et.Exercises)
            .HasForeignKey(e => e.ExerciseTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
