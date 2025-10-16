using Azure;
using Azure.AI.Vision.ImageAnalysis;
using MauiVision.Configuration;
using SkiaSharp;
using System.Diagnostics.Contracts;
using System.Drawing;
using Vision.Core.Models;

namespace MauiVision.Services
{
    public class AzureAiVision : IAiVision
    {
        private readonly ISettings _settings;

        public AzureAiVision(ISettings settings)
        {
            _settings = settings;
        }

        private VisionDetection MapAzureAIResult(ImageAnalysisResult imageAnalysisResult)
        {
            var visionDetection = new VisionDetection();

            visionDetection.Summary = imageAnalysisResult.Caption.Text;

            //Objects

            if (imageAnalysisResult.Objects != null && imageAnalysisResult.Objects.Values.Count > 0)
            {
                visionDetection.DetectedObjects = new List<VisionObject>();
                foreach (DetectedObject detectedObject in imageAnalysisResult.Objects.Values)
                {
                    if (detectedObject.Tags.Count > 0)
                    {
                        VisionObject visionObject = new VisionObject();

                        visionObject.Summary = detectedObject.Tags[0].Name;
                        visionObject.Confidence = detectedObject.Tags[0].Confidence;
                        visionObject.BoundingBox = new VisionBoundingBox(detectedObject.BoundingBox.X, detectedObject.BoundingBox.Y, detectedObject.BoundingBox.Width, detectedObject.BoundingBox.Height);
                        visionDetection.DetectedObjects.Add(visionObject);

                        visionDetection.DetectedObjects.Add(visionObject);
                    }
                }
            }

            // Dense Captions

            if (imageAnalysisResult.DenseCaptions != null && imageAnalysisResult.DenseCaptions.Values.Count > 0)
            {
                visionDetection.DetectedObjects = new List<VisionObject>();
                foreach (DenseCaption denseCaption in imageAnalysisResult.DenseCaptions.Values)
                {
                    VisionObject visionObject = new VisionObject();
                    visionObject.Summary = denseCaption.Text;
                    visionObject.Confidence = denseCaption.Confidence;
                    visionObject.BoundingBox = new VisionBoundingBox(denseCaption.BoundingBox.X, denseCaption.BoundingBox.Y, denseCaption.BoundingBox.Width, denseCaption.BoundingBox.Height);
                    visionDetection.DetectedObjects.Add(visionObject);

                    visionDetection.DetectedObjects.Add(visionObject);
                }
            }

            // OCR

            if (imageAnalysisResult.Read != null && imageAnalysisResult.Read.Blocks.Count > 0)
            { 
                    visionDetection.DetectedTextGroupings = new List<VisionTextGrouping>();
               
                foreach (DetectedTextBlock block in imageAnalysisResult.Read.Blocks)
                {
                    VisionTextGrouping visionTextGrouping = new VisionTextGrouping();
                    
                    visionTextGrouping.GroupingLines = new List<VisionText>();
                    foreach (DetectedTextLine line in block.Lines)
                    {
                        VisionText visionText = new VisionText();
                        visionText.Summary = line.Text;
                        visionText.BoundingPolygon = new List<VisionPoint>();
                        foreach (var boundingPoint in line.BoundingPolygon)
                        {
                            visionText.BoundingPolygon.Add(new VisionPoint(boundingPoint.X, boundingPoint.Y));
                        }
                        visionTextGrouping.GroupingLines.Add(visionText);
                    }
                    visionDetection.DetectedTextGroupings.Add(visionTextGrouping);
                }
              
            }


            return visionDetection;
        }


 /*       private void AnnotateReadResult(ImageAnalysisResult result, SKCanvas canvas, SKPaint paint)
        {
            foreach (DetectedTextBlock block in result.Read.Blocks)
                foreach (DetectedTextLine line in block.Lines)
                {
                    using (SKPath path = new SKPath())
                    {
                        for (int index = 0; index < line.BoundingPolygon.Count; index++)
                        {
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

                        canvas.DrawPath(path, paint);

                    }

                    foreach (DetectedTextWord word in line.Words)
                    {
                        foreach (var boundingPoint in word.BoundingPolygon)
                        {
                            SKPoint skPoint = new SKPoint() { X = boundingPoint.X, Y = boundingPoint.Y };
                            canvas.DrawPoint(skPoint, paint);
                        }
                    }
                }
        }
 */
        public async Task<VisionDetection> ReadImage(Stream stream)
        {
            ImageAnalysisClient client;
            BinaryData imageData;
            SetupAzureAiClient(stream, out client, out imageData);

            ImageAnalysisResult result = await client.AnalyzeAsync(imageData,
                        VisualFeatures.Caption | VisualFeatures.Read,
                        new ImageAnalysisOptions { GenderNeutralCaption = true });


            return MapAzureAIResult(result);


          /*  if (annotateImage)
            {
                var image = SKImage.FromEncodedData(imageData);
                SKBitmap bmp = SKBitmap.FromImage(image);
                SKCanvas canvas = new(bmp);

                SKPaint paint = new SKPaint
                {
                    Style = SKPaintStyle.Stroke,
                    Color = SKColors.Red,
                    StrokeWidth = 2
                };

                AnnotateReadResult(result, canvas, paint);
                AnnotateDenseCaptions(result, canvas, paint);
                SKFileWStream fs = new(outputFilename);
                bmp.Encode(fs, SKEncodedImageFormat.Jpeg, quality: 85);
            }

            return result.Read;
            */
        }

        public async Task<VisionDetection> AnalyseDenseCaptions(Stream stream)
        {
            ImageAnalysisClient client;
            BinaryData imageData;
            SetupAzureAiClient(stream, out client, out imageData);

            ImageAnalysisResult result = await client.AnalyzeAsync(imageData,
                        VisualFeatures.Caption | VisualFeatures.DenseCaptions,
                        new ImageAnalysisOptions { GenderNeutralCaption = true });

            return MapAzureAIResult(result);

            /*            if (annotateImage)
                        {
                            var image = SKImage.FromEncodedData(imageData);
                            SKBitmap bmp = SKBitmap.FromImage(image);
                            SKCanvas canvas = new(bmp);

                            //                SKColor boundingBoxColor = new SKColor(255, 0, 0);

                            SKPaint paint = new SKPaint
                            {
                                Style = SKPaintStyle.Stroke,
                                Color = SKColors.Red,
                                StrokeWidth = 2
                            };

                            AnnotateDenseCaptions(result, canvas, paint);
                            SKFileWStream fs = new(outputFilename);
                            bmp.Encode(fs, SKEncodedImageFormat.Jpeg, quality: 85);
                        }

                        return result.DenseCaptions;*/
        }

        public async Task<VisionDetection> AnalyseObjects(Stream stream)
        {
            ImageAnalysisClient client;
            BinaryData imageData;
            SetupAzureAiClient(stream, out client, out imageData);

            ImageAnalysisResult result = await client.AnalyzeAsync(imageData,
                        VisualFeatures.Caption | VisualFeatures.Objects,
                        new ImageAnalysisOptions { GenderNeutralCaption = true });

            return MapAzureAIResult(result);
        }


        private void SetupAzureAiClient(Stream stream, out ImageAnalysisClient client, out BinaryData imageData)
        {
            string key = _settings.AzureAiVisionKey;
            string endpoint = _settings.AzureAiVisionEndpoint;

            client = new ImageAnalysisClient(
                new Uri(endpoint),
                new AzureKeyCredential(key));

            imageData = BinaryData.FromStream(stream);
        }
    }
}

