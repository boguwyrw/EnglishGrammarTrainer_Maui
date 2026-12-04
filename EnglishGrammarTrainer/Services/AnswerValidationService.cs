using EnglishGrammarTrainer.Models;
using System.Text.RegularExpressions;

namespace EnglishGrammarTrainer.Services;

public class AnswerValidationService
{
    public bool ValidateAnswer(
        ExerciseQuestion question,
        string userAnswer)
    {
        if (string.IsNullOrWhiteSpace(userAnswer))
            return false;

        string normalizedAnswer = NormalizeAnswer(userAnswer);

        return question.CorrectAnswers.Any(correctAnswer =>
            NormalizeAnswer(correctAnswer) == normalizedAnswer);
    }

    private static string NormalizeAnswer(string answer)
    {
        answer = answer.Trim().ToLowerInvariant();

        answer = answer.Replace('’', '\'');

        answer = Regex.Replace(answer, @"\s+", " ");

        answer = answer.TrimEnd('.', '!', '?').TrimEnd();

        return answer;
    }
}