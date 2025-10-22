namespace AnhTuanMVC.Models
{
    public class NewsArticleViewModel
    {
        public int NewsArticleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;

        public List<TagViewModel> Tags { get; set; } = new List<TagViewModel>();
    }
}
