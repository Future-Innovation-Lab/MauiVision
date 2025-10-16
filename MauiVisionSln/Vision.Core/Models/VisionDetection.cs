namespace Vision.Core.Models
{
    public class VisionDetection
    {
        public string? Summary { get; set; }
        public IList<VisionObject>? DetectedObjects { get; set; }
        public IList<VisionTextGrouping>? DetectedTextGroupings { get; set; }
        public IList<VisionObject>? DetectedCaptions { get; set; }
    }
}
