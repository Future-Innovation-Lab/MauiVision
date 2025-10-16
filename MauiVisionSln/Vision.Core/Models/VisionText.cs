using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Core.Models
{
    public class VisionText
    {
        public string? Summary { get; set; }
        public IList<VisionPoint>? BoundingPolygon { get; set; }    
        public double Confidence { get; set; }
    }
}
