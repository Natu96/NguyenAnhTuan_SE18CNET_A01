namespace AnhTuanMVC.Models
{
    public class CategoryViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int NewsCount { get; set; }   // số bài báo thuộc Category này
    }
}
