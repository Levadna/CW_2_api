namespace CW_2_api.Models
{
    public class MessageFilter
    {
        public string? From { get; set; }
        public DateTime? Date { get; set; }
        public string? Text { get; set; }

        public string? To { get; set; }
        public bool? Delivered { get; set; }
    }
}
