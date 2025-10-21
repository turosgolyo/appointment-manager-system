namespace Forma.Database.Entities;

[Table("WorkoutSession")]
public class WorkoutSessionEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [StringLength(64)]
    public string? Notes { get; set; }

    public TimeSpan? Duration { get; set; }

    public bool IsCompleted { get; set; }

    [Required]
    public int WorkoutId { get; set; }
    public virtual WorkoutEntity Workout { get; set; }
}
