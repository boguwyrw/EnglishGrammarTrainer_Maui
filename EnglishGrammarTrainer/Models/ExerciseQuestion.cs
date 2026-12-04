namespace EnglishGrammarTrainer.Models;

public class ExerciseQuestion
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public GrammarTense Tense { get; set; }

    public ExerciseType Type { get; set; }

    public string Instruction { get; set; } = string.Empty;

    public string Question { get; set; } = string.Empty;

    public List<string> Options { get; set; } = new();

    public List<string> CorrectAnswers { get; set; } = new();

    public string Explanation { get; set; } = string.Empty;
}