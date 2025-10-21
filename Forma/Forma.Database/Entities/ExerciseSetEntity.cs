namespace Forma.Database.Entities;

[Table("ExerciseSet")]
public class ExerciseSetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required]
    public int? SetNumber { get; set; }
    
    public int? Repetitions { get; set; }
    
    public double? Distance { get; set; }
    
    public double? Weight { get; set; }
    
    public TimeSpan? Duration { get; set; }
    
    public TimeSpan? RestDuration { get; set; }

    [StringLength(64)]
    public string Notes { get; set; }

    [Required]
    public int ExerciseId { get; set; }
    public virtual ExerciseEntity Exercise { get; set; }

    [Required]
    public int ExerciseLogId { get; set; }
    public virtual ExerciseLogEntity ExerciseLog { get; set; }
}
