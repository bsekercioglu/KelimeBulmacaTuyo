namespace KelimeBulmaca.Models
{
    public class WordGrid
    {
        public List<Word> Words { get; set; } = new();
        public int LetterCount { get; set; }
        public List<string> SelectedPositions { get; set; } = new(); // Format: "index:letter" örn: "0:A", "3:K"
    }
}
