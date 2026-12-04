namespace EnglishGrammarTrainer.Models;

public class ExerciseSettings
{
    public GrammarTense Tense { get; set; }
        = GrammarTense.PresentSimple;

    public ExerciseType Type { get; set; }
        = ExerciseType.MultipleChoice;

    public int QuestionCount { get; set; } = 10;
}