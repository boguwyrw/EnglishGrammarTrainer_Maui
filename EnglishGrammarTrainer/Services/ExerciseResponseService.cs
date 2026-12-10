using System.Text.Json;
using System.Text.Json.Serialization;
using EnglishGrammarTrainer.Models;

namespace EnglishGrammarTrainer.Services;

public class ExerciseResponseService
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter(
                allowIntegerValues: false)
        }
    };

    public List<ExerciseQuestion> ParseQuestions(
        string response,
        ExerciseSettings settings)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            throw new InvalidOperationException(
                "Gemini returned an empty response.");
        }

        string json = CleanResponse(response);

        var result = JsonSerializer.Deserialize<ExerciseResponse>(
            json,
            _jsonOptions);

        if (result?.Questions is null)
        {
            throw new InvalidOperationException(
                "No questions were returned.");
        }

        ValidateQuestions(result.Questions, settings);

        return result.Questions;
    }

    private static string CleanResponse(string response)
    {
        string json = response.Trim();

        if (json.StartsWith("```json",
            StringComparison.OrdinalIgnoreCase))
        {
            json = json[7..];
        }
        else if (json.StartsWith("```"))
        {
            json = json[3..];
        }

        if (json.EndsWith("```"))
        {
            json = json[..^3];
        }

        return json.Trim();
    }

    private static void ValidateQuestions(
        List<ExerciseQuestion> questions,
        ExerciseSettings settings)
    {
        if (questions.Count != settings.QuestionCount)
        {
            throw new InvalidOperationException(
                $"Expected {settings.QuestionCount} questions, " +
                $"but received {questions.Count}.");
        }

        var uniqueQuestions = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var question in questions)
        {
            if (question is null)
            {
                throw new InvalidOperationException(
                    "An empty question was returned.");
            }

            ValidateQuestion(question, settings);

            if (!uniqueQuestions.Add(question.Question.Trim()))
            {
                throw new InvalidOperationException(
                    "Duplicate questions were generated.");
            }

            question.Id = Guid.NewGuid();
        }
    }

    private static void ValidateQuestion(
        ExerciseQuestion question,
        ExerciseSettings settings)
    {
        if (string.IsNullOrWhiteSpace(question.Question) ||
            string.IsNullOrWhiteSpace(question.Instruction) ||
            string.IsNullOrWhiteSpace(question.Explanation))
        {
            throw new InvalidOperationException(
                "Question contains missing information.");
        }

        if (!Enum.IsDefined(question.Tense) ||
            question.Tense == GrammarTense.Mixed)
        {
            throw new InvalidOperationException(
                "Invalid grammar tense.");
        }

        if (!Enum.IsDefined(question.Type) ||
            question.Type == ExerciseType.Mixed)
        {
            throw new InvalidOperationException(
                "Invalid exercise type.");
        }

        if (settings.Tense != GrammarTense.Mixed &&
            question.Tense != settings.Tense)
        {
            throw new InvalidOperationException(
                "Question has an incorrect grammar tense.");
        }

        if (settings.Type != ExerciseType.Mixed &&
            question.Type != settings.Type)
        {
            throw new InvalidOperationException(
                "Question has an incorrect exercise type.");
        }

        if (question.CorrectAnswers is null ||
            question.CorrectAnswers.Count == 0 ||
            question.CorrectAnswers.Any(
                string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException(
                "Question has no valid correct answers.");
        }

        if (question.Options is null)
        {
            throw new InvalidOperationException(
                "Question options are missing.");
        }

        if (question.Type == ExerciseType.MultipleChoice)
        {
            ValidateMultipleChoice(question);
        }
        else if (question.Options.Count != 0)
        {
            throw new InvalidOperationException(
                "Text exercises must not contain options.");
        }
    }

    private static void ValidateMultipleChoice(
        ExerciseQuestion question)
    {
        if (question.Options.Count != 4 ||
            question.Options.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException(
                "Multiple Choice requires four valid options.");
        }

        int uniqueOptions = question.Options
            .Select(option => option.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        if (uniqueOptions != 4)
        {
            throw new InvalidOperationException(
                "Multiple Choice contains duplicate options.");
        }

        if (question.CorrectAnswers.Count != 1)
        {
            throw new InvalidOperationException(
                "Multiple Choice requires one correct answer.");
        }

        if (!question.Options.Contains(
            question.CorrectAnswers[0]))
        {
            throw new InvalidOperationException(
                "Correct answer is missing from the options.");
        }
    }

    private class ExerciseResponse
    {
        public List<ExerciseQuestion>? Questions { get; set; }
    }
}