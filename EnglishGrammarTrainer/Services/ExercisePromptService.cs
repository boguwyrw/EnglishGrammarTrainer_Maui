using EnglishGrammarTrainer.Models;

namespace EnglishGrammarTrainer.Services;

public class ExercisePromptService
{
    public string CreatePrompt(ExerciseSettings settings)
    {
        string tense = settings.Tense switch
        {
            GrammarTense.PresentSimple =>
                "Present Simple only.",

            GrammarTense.PastSimple =>
                "Past Simple only.",

            GrammarTense.Mixed =>
                "Present Simple and Past Simple in balanced proportions.",

            _ => throw new ArgumentOutOfRangeException(
                nameof(settings.Tense))
        };

        string exerciseType = settings.Type switch
        {
            ExerciseType.MultipleChoice =>
                "MultipleChoice only.",

            ExerciseType.FillInTheBlanks =>
                "FillInTheBlanks only.",

            ExerciseType.SentenceTransformation =>
                "SentenceTransformation only.",

            ExerciseType.Translation =>
                "Translation only.",

            ExerciseType.Mixed =>
                "All four exercise types in balanced proportions.",

            _ => throw new ArgumentOutOfRangeException(
                nameof(settings.Type))
        };

        return $$"""
            You are an English grammar teacher for Polish students.

            Generate exactly {{settings.QuestionCount}} unique exercises.

            Grammar tense: {{tense}}
            Exercise type: {{exerciseType}}
            Difficulty: A1-A2.

            GENERAL RULES:
            - Generate exactly the requested number of exercises.
            - Do not repeat questions within the set.
            - Use diverse verbs, subjects and everyday situations.
            - Write instructions and explanations in Polish.
            - Write correct answers in English.
            - Include valid alternative answers where applicable.
            - Randomize the order of generated exercises.
            - Each exercise must have a concrete tense and type.
            - Never use Mixed as an individual tense or type.

            MULTIPLE CHOICE:
            - Use a sentence containing one blank.
            - Provide exactly four distinct options.
            - Only one option can be correct.
            - Randomize the position of the correct option.
            - Include exactly one correct answer.

            FILL IN THE BLANKS:
            - Use a sentence with one blank and a verb in parentheses.
            - The correct answer must contain only the missing word
              or phrase.
            - Return an empty options array.

            SENTENCE TRANSFORMATION:
            - Provide a complete English sentence.
            - Specify the required transformation in Polish.
            - Use affirmative, negative and interrogative forms.
            - Preserve the original meaning where applicable.
            - Include contracted and full forms where applicable.
            - Return an empty options array.

            TRANSLATION:
            - Provide a Polish sentence to translate into English.
            - Require the selected grammatical tense.
            - Include valid alternative English translations.
            - Return an empty options array.

            RESPONSE FORMAT:
            Return only valid JSON.
            Do not include Markdown or additional comments.

            {
              "questions": [
                {
                  "tense": "PresentSimple",
                  "type": "MultipleChoice",
                  "instruction": "Wybierz poprawną odpowiedź.",
                  "question": "She ___ breakfast every morning.",
                  "options": ["eat", "eats", "eating", "ate"],
                  "correctAnswers": ["eats"],
                  "explanation": "W trzeciej osobie liczby pojedynczej dodajemy końcówkę -s."
                }
              ]
            }

            Allowed tense values:
            PresentSimple, PastSimple.

            Allowed type values:
            MultipleChoice, FillInTheBlanks,
            SentenceTransformation, Translation.

            The JSON example demonstrates the required structure only.
            Follow the requested tense, exercise type and question count.
            """;
    }
}