namespace Forma.Database.Entities;

[Table("Exercise")]
[Index(nameof(Name), IsUnique = true)]
public class ExerciseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string Name { get; set; }

    public virtual ICollection<WorkoutExerciseEntity> WorkoutExercises { get; set; } = new List<WorkoutExerciseEntity>();

    [Required]
    public int ExerciseTypeId { get; set; }
    public virtual ExerciseTypeEntity ExerciseType { get; set; }

    }
