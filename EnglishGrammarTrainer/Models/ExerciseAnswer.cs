namespace EnglishGrammarTrainer.Models;

public class ExerciseAnswer
{
    public ExerciseQuestion Question { get; set; } = new();

    public string UserAnswer { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }

    public TimeSpan TimeSpent { get; set; }
}