
using AnhTuanMVC.Models;

namespace AnhTuanMVC.Models

{
    public class ReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Kết quả thống kê
        public int TotalArticles { get; set; }
        public List<NewsArticleViewModel> Articles { get; set; } = new List<NewsArticleViewModel>();
    }
}
