namespace ClaimTheSquare
{
    public class TextObject
    {
        public int Index { get; set; } = -1;
        public string Text { get; set; } = "";
        public string BackColor { get; set; } = "white";
        public string ForeColor { get; set; } = "black";

        public bool IsValid()
        {
            return Index >= 0 && Index < 64 && !string.IsNullOrWhiteSpace(Text)
                && !string.IsNullOrWhiteSpace(ForeColor) && !string.IsNullOrWhiteSpace(BackColor);
        }
    }
}