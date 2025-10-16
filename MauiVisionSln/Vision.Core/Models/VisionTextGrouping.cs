using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Core.Models
{
    public class VisionTextGrouping
    {
        public string? Summary { get; set; }
        public IList<VisionText>? GroupingLines { get; set; }
    }
}
