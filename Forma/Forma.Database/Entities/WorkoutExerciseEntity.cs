namespace Forma.Database.Entities;

[Table("WorkoutExercise")]
public class WorkoutExerciseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int Order { get; set; }

    public int WorkoutId { get; set; }
    public virtual WorkoutEntity Workout { get; set; }

    public int ExerciseId { get; set; }
    public virtual ExerciseEntity Exercise{ get; set; }
}
