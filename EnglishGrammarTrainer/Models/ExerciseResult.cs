namespace EnglishGrammarTrainer.Models;

public class ExerciseResult
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public ExerciseSettings Settings { get; set; } = new();

    public List<ExerciseAnswer> Answers { get; set; } = new();

    public DateTime StartedAt { get; set; }

    public DateTime CompletedAt { get; set; }

    public int TotalQuestions => Answers.Count;

    public int CorrectAnswers =>
        Answers.Count(answer => answer.IsCorrect);

    public int IncorrectAnswers =>
        TotalQuestions - CorrectAnswers;

    public double ScorePercentage =>
        TotalQuestions == 0
            ? 0
            : (double)CorrectAnswers / TotalQuestions * 100;

    public TimeSpan TimeSpent =>
        CompletedAt - StartedAt;
}