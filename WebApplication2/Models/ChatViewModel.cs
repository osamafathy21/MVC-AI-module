using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class ChatViewModel
    {
        [Display(Name = "السؤال")]
        public string Question { get; set; } = string.Empty;

        [Display(Name = "الإجابة")]
        public string Answer { get; set; } = "الرد سيظهر هنا بعد إرسال السؤال...";
    }
}
