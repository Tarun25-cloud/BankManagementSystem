namespace RazorMvcApp.Models
{
    public class HomeViewModel
    {
        public string Title { get; set; } = "Welcome to Our MVC Application";
        public string Message { get; set; } = "This is a sample Razor page in .NET MVC";
        public DateTime CurrentTime { get; set; } = DateTime.Now;
        public List<string> Features { get; set; } = new List<string>
        {
            "Responsive Design",
            "Modern UI Components",
            "Server-side Rendering",
            "Model Binding",
            "Validation Support"
        };
    }
}