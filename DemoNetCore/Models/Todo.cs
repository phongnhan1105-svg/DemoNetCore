using System.ComponentModel.DataAnnotations;

namespace DemoNetCoreMVC.Models
{
    public class Todo
    {
        [Display(Name = "Mã công việc")]
        public int Id { get; set; }

        [Display(Name = "Tên công việc")]
        [Required(ErrorMessage = "Bắt buộc nhập tên công việc")]
        public string Name { get; set; }

        [Display(Name = "Trạng thái hoàn thành")]
        public bool IsDone { get; set; }
    }
}
