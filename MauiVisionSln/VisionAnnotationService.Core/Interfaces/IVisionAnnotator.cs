using SkiaSharp;
using Vision.Core.Models;

namespace VisionAnnotation.Service.Interfaces
{
    public interface IVisionAnnotator
    {
        void AnnotateDenseCaptions(VisionDetection result, SKCanvas canvas, SKPaint paint, bool captionImage);
        void AnnotateObjects(VisionDetection result, SKCanvas canvas, SKPaint paint, bool captionImage);
        void AnnotateOcrResult(VisionDetection result, SKCanvas canvas, SKPaint paint, bool captionImage);
        void AnnotateVisionObject(VisionObject visionObject, SKCanvas canvas, SKPaint paint, bool captionImage);
        void AnnotateVisionText(VisionText visionText, SKCanvas canvas, SKPaint paint, bool captionImage);
    }
}
