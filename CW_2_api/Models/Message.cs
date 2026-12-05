namespace CW_2_api.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string From { get; set; }
        public string Text { get; set; }
        public DateTime DateTime { get; set; }

        public string To { get; set; }
        public bool Delivered { get; set; }
    }
}
