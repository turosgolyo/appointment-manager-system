namespace Forma.Database.Entities;

[Table("ExerciseLog")]
public class ExerciseLogEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int? RepetitionsDone { get; set; }

    public double? WeightUsed { get; set; }

    public TimeSpan? Duration { get; set; }

    public double? Distance { get; set; }

    public string? Notes { get; set; }

}
