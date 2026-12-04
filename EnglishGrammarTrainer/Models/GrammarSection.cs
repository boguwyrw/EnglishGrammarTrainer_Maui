namespace EnglishGrammarTrainer.Models;

public class GrammarSection
{
    public string Title { get; set; } = string.Empty;

    public string Subtitle { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Formula { get; set; } = string.Empty;

    public List<GrammarExample> Examples { get; set; } = new();
}