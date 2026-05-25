namespace MailAutomationApp.Models
{
    public class EmailRequest
    {
        public List<string> Recipients { get; set; }
            = new List<string>();

        public string Subject { get; set; }
            = string.Empty;

        public string Body { get; set; }
            = string.Empty;
    }
}