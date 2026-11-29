namespace PlateformeKaypic.Models
{
    public class ChatMessageViewModel
    {
        public string Sender { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsMine { get; set; }
    }
}
