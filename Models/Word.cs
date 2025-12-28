namespace KelimeBulmaca.Models
{
    public class Word
    {
        public string Text { get; set; } = string.Empty;
        public int Length => Text.Length;
    }
}
