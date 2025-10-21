namespace Forma.Database.Entities;

[Table("ExerciseType")]

public class ExerciseTypeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required]
    [StringLength(64)]
    public string Name { get; set; }

    [Required]
    public bool HasRepetitions { get; set; }

    [Required]
    public bool HasWeight { get; set; }

    [Required]
    public bool HasDuration { get; set; }

    [Required]
    public bool HasDistance { get; set; }

    public virtual ICollection<ExerciseEntity> Exercises { get; set; } = new List<ExerciseEntity>();
}
