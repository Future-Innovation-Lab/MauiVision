using System.Drawing;

namespace Vision.Core.Models
{
    public class VisionObject
    {
        public string? Summary { get; set; }
        public VisionBoundingBox? BoundingBox { get; set; }
        public double Confidence { get; set; }

    }
}
