namespace ClaimTheSquare
{
    public class ClaimSquareRequest
    {
        public int Index { get; set; } = -1;
        public string Text { get; set; } = "";
        public string ForeColor { get; set; } = "black";
        public string BackColor { get; set; } = "white";

        public TextObject ToTextObject() => new TextObject
        {
            Index = Index,
            Text = Text,
            ForeColor = ForeColor,
            BackColor = BackColor
        };
    }
}