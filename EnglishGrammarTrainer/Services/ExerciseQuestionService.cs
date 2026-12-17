using EnglishGrammarTrainer.Models;

namespace EnglishGrammarTrainer.Services;

public class ExerciseQuestionService
{
    private readonly GeminiApiService _geminiApiService;
    private readonly ExercisePromptService _promptService;
    private readonly ExerciseResponseService _responseService;

    public ExerciseQuestionService(
        GeminiApiService geminiApiService,
        ExercisePromptService promptService,
        ExerciseResponseService responseService)
    {
        _geminiApiService = geminiApiService;
        _promptService = promptService;
        _responseService = responseService;
    }

    private readonly List<ExerciseQuestion> _questions;

    public ExerciseQuestionService()
    {
        _questions = new List<ExerciseQuestion>();

        _questions.AddRange(GetPresentSimpleQuestions());
        _questions.AddRange(GetPastSimpleQuestions());
    }

    public async Task<List<ExerciseQuestion>> GetQuestionsAsync(
    ExerciseSettings settings,
    CancellationToken cancellationToken = default)
    {
        if (settings.QuestionCount is not (5 or 10 or 15 or 20))
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings.QuestionCount));
        }

        string prompt = _promptService.CreatePrompt(settings);

        string response =
            await _geminiApiService.GenerateContentAsync(
                prompt,
                cancellationToken);

        return _responseService.ParseQuestions(
            response,
            settings);
    }

    public const int BatchSize = 5;

    public async Task<List<ExerciseQuestion>> GetQuestionBatchAsync(
        ExerciseSettings settings,
        CancellationToken cancellationToken = default)
    {
        var batchSettings = new ExerciseSettings
        {
            Tense = settings.Tense,
            Type = settings.Type,
            QuestionCount = BatchSize
        };

        return await GetQuestionsAsync(
            batchSettings,
            cancellationToken);
    }

    public List<ExerciseQuestion> GetQuestions(
        ExerciseSettings settings)
    {
        IEnumerable<ExerciseQuestion> questions = _questions;

        if (settings.Tense != GrammarTense.Mixed)
        {
            questions = questions.Where(question =>
                question.Tense == settings.Tense);
        }

        if (settings.Type != ExerciseType.Mixed)
        {
            questions = questions.Where(question =>
                question.Type == settings.Type);
        }

        return questions
            .OrderBy(_ => Random.Shared.Next())
            .Take(settings.QuestionCount)
            .ToList();
    }

    private static List<ExerciseQuestion>
        GetPresentSimpleQuestions()
    {
        return new List<ExerciseQuestion>
        {
            new()
            {
                Tense = GrammarTense.PresentSimple,
                Type = ExerciseType.MultipleChoice,
                Instruction = "Wybierz poprawną odpowiedź.",
                Question = "She ___ tennis every Monday.",
                Options = new()
                {
                    "play", "plays", "playing", "played"
                },
                CorrectAnswers = new()
                {
                    "plays"
                },
                Explanation = "W trzeciej osobie liczby pojedynczej dodajemy końcówkę -s."
            },
            new()
            {
                Tense = GrammarTense.PresentSimple,
                Type = ExerciseType.FillInTheBlanks,
                Instruction = "Uzupełnij lukę odpowiednią formą czasownika.",
                Question = "He ___ (go) to school every day.",
                CorrectAnswers = new()
                {
                    "goes"
                },
                Explanation = "Czasownik go w trzeciej osobie liczby pojedynczej przyjmuje formę goes."
            },
            new()
            {
                Tense = GrammarTense.PresentSimple,
                Type = ExerciseType.SentenceTransformation,
                Instruction = "Zamień zdanie na przeczące.",
                Question = "She likes coffee.",
                CorrectAnswers = new()
                {
                    "She doesn't like coffee.",
                    "She does not like coffee."
                },
                Explanation = "Po doesn't lub does not używamy podstawowej formy czasownika."
            },
            new()
            {
                Tense = GrammarTense.PresentSimple,
                Type = ExerciseType.Translation,
                Instruction = "Przetłumacz zdanie na język angielski.",
                Question = "Ona codziennie czyta książki.",
                CorrectAnswers = new()
                {
                    "She reads books every day.",
                    "She reads books each day.",
                    "She reads books daily.",
                    "Every day she reads books."
                },
                Explanation = "W Present Simple dla she używamy formy reads."
            }
        };
    }

    private static List<ExerciseQuestion>
        GetPastSimpleQuestions()
    {
        return new List<ExerciseQuestion>
        {
            new()
            {
                Tense = GrammarTense.PastSimple,
                Type = ExerciseType.MultipleChoice,
                Instruction = "Wybierz poprawną odpowiedź.",
                Question = "She ___ tennis yesterday.",
                Options = new()
                {
                    "play", "plays", "playing", "played"
                },
                CorrectAnswers = new()
                {
                    "played"
                },
                Explanation = "W Past Simple do czasowników regularnych dodajemy końcówkę -ed."
            },
            new()
            {
                Tense = GrammarTense.PastSimple,
                Type = ExerciseType.FillInTheBlanks,
                Instruction = "Uzupełnij lukę odpowiednią formą czasownika.",
                Question = "He ___ (go) to school yesterday.",
                CorrectAnswers = new()
                {
                    "went"
                },
                Explanation = "Go jest czasownikiem nieregularnym. Jego forma przeszła to went."
            },
            new()
            {
                Tense = GrammarTense.PastSimple,
                Type = ExerciseType.SentenceTransformation,
                Instruction = "Zamień zdanie na przeczące.",
                Question = "She liked coffee.",
                CorrectAnswers = new()
                {
                    "She didn't like coffee.",
                    "She did not like coffee."
                },
                Explanation = "Po didn't lub did not używamy podstawowej formy czasownika."
            },
            new()
            {
                Tense = GrammarTense.PastSimple,
                Type = ExerciseType.Translation,
                Instruction = "Przetłumacz zdanie na język angielski.",
                Question = "Ona wczoraj przeczytała książkę.",
                CorrectAnswers = new()
                {
                    "She read a book yesterday.",
                    "Yesterday she read a book.",
                    "Yesterday, she read a book."
                },
                Explanation = "Czasownik read w Past Simple zachowuje pisownię formy podstawowej, ale zmienia wymowę."
            }
        };
    }
}