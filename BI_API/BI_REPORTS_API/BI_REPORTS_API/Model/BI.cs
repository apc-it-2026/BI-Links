namespace BI_REPORTS_API.Model
{
    public class BI
    { 
        public string? name { get; set; }
        public string? color { get; set; }
        public string? bordercolor { get; set; } 
        public string? url { get; set;}
        public string? visible { get; set; }
    }
    public class BILinkModel
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public string BorderColor { get; set; }
        public string Url { get; set; }
        public string Visible { get; set; }
    }
}
