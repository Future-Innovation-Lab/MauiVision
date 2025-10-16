using SkiaSharp;
using Vision.Core.Models;
using VisionAnnotation.Service.Interfaces;
using System.Drawing;
using System;

namespace VisionAnnotation.Service.Services
{
    public class SkiaVisionAnnotator : IVisionAnnotator
    {
        public void AnnotateVisionObject(VisionObject visionObject, SKCanvas canvas, SKPaint paint, bool captionImage=false)
        {
            if (visionObject == null)
                return;

            if (captionImage)
                canvas.DrawText(visionObject.Summary, visionObject.BoundingBox.X, visionObject.BoundingBox.Y - 10, paint);

            canvas.DrawRect(visionObject.BoundingBox.X, visionObject.BoundingBox.Y, visionObject.BoundingBox.Width, visionObject.BoundingBox.Height, paint);
        }

        public void AnnotateVisionText(VisionText visionText, SKCanvas canvas, SKPaint paint, bool captionImage=false)
        {
            float leftMost = float.MaxValue;
            float topMost = float.MaxValue;

            if (visionText == null)
                return;

            using (SKPath path = new SKPath())
            {
                for (int index = 0; index < visionText.BoundingPolygon.Count; index++)
                {
                    if (visionText.BoundingPolygon[index].X < leftMost)
                        leftMost = visionText.BoundingPolygon[index].X;

                    if (visionText.BoundingPolygon[index].Y < topMost)
                        leftMost = visionText.BoundingPolygon[index].Y;

                    SKPoint skPoint = new SKPoint() { X = visionText.BoundingPolygon[index].X, Y = visionText.BoundingPolygon[index].Y };

                    if (index == 0)
                    {
                        path.MoveTo(skPoint);
                    }
                    else
                    {
                        path.LineTo(skPoint);
                    }
                }

                path.Close();

                if (captionImage)
                    canvas.DrawText(visionText.Summary, leftMost, topMost - 10, paint);

                canvas.DrawPath(path, paint);

            }
        }


        public void AnnotateDenseCaptions(VisionDetection result, SKCanvas canvas, SKPaint paint, bool captionImage = false)
        {
            if (result.DetectedCaptions == null)
                return;

            foreach (VisionObject caption in result.DetectedCaptions)
            {

                if (captionImage)
                    canvas.DrawText(caption.Summary, caption.BoundingBox.X, caption.BoundingBox.Y - 10, paint);

                canvas.DrawRect(caption.BoundingBox.X, caption.BoundingBox.Y, caption.BoundingBox.Width, caption.BoundingBox.Height, paint);
            }
        }

        public void AnnotateObjects(VisionDetection result, SKCanvas canvas, SKPaint paint, bool captionImage = false)
        {
            if (result == null || result.DetectedObjects == null)
                return;

            foreach (VisionObject detectedObject in result.DetectedObjects)
            {
                if (captionImage)
                    canvas.DrawText(detectedObject.Summary, detectedObject.BoundingBox.X, detectedObject.BoundingBox.Y - 10, paint);

                canvas.DrawRect(detectedObject.BoundingBox.X, detectedObject.BoundingBox.Y, detectedObject.BoundingBox.Width, detectedObject.BoundingBox.Height, paint);
            }
        }

        public void AnnotateOcrResult(VisionDetection result, SKCanvas canvas, SKPaint paint, bool captionImage = false)
        {
            float leftMost = float.MaxValue;
            float topMost = float.MaxValue;

            if (result.DetectedTextGroupings == null)
                return;

            foreach (VisionTextGrouping grouping in result.DetectedTextGroupings)
                foreach (VisionText line in grouping.GroupingLines)
                {


                    using (SKPath path = new SKPath())
                    {
                        for (int index = 0; index < line.BoundingPolygon.Count; index++)
                        {
                            if (line.BoundingPolygon[index].X < leftMost)
                                leftMost = line.BoundingPolygon[index].X;

                            if (line.BoundingPolygon[index].Y < topMost)
                                leftMost = line.BoundingPolygon[index].Y;

                            SKPoint skPoint = new SKPoint() { X = line.BoundingPolygon[index].X, Y = line.BoundingPolygon[index].Y };

                            if (index == 0)
                            {
                                path.MoveTo(skPoint);
                            }
                            else
                            {
                                path.LineTo(skPoint);
                            }
                        }

                        
                        path.Close();

                        if (captionImage)
                            canvas.DrawText(line.Summary, leftMost, topMost - 10, paint);

                        canvas.DrawPath(path, paint);

                    }
                }
        }
    }
}
