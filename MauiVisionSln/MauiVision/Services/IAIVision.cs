
using Azure.AI.Vision.ImageAnalysis;
using Vision.Core.Models;

namespace MauiVision.Services
{
    public interface IAiVision
    {
        Task<VisionDetection> ReadImage(Stream stream);
        Task<VisionDetection> AnalyseDenseCaptions(Stream stream);
        Task<VisionDetection> AnalyseObjects(Stream stream);

    }
}
