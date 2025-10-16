using CommunityToolkit.Mvvm.Input;
using MauiVision.Services;
using SkiaSharp;
using Vision.Core.Models;
using VisionAnnotation.Service.Interfaces;

namespace MauiVision.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private string _lastUnprocessedPhotoName;
        private string _lastProcessedPhotoName;
        private IAiVision _aiVision;
        private IAlertDialogService _alertDialogService;
        private IVisionAnnotator _visionAnnotator;

        private ImageSource _analysedImage;

        public ImageSource AnalysedImage
        {
            get { return _analysedImage; }
            set { _analysedImage = value;

                OnPropertyChanged();
            }
        }

        private string _imageCaption;

        public string ImageCaption
        {
            get { return _imageCaption; }
            set
            {
                _imageCaption = value;

                OnPropertyChanged();
            }
        }


        public MainViewModel(IAiVision vision, IAlertDialogService alertDialogService, IVisionAnnotator visionAnnotator)
        {
            _aiVision = vision;
            _alertDialogService = alertDialogService;
            _visionAnnotator = visionAnnotator;
            ImageCaption = "Take a photo to get started";
            
            _lastUnprocessedPhotoName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "lastunprocessedphoto.jpg");
            _lastProcessedPhotoName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "lastprocessedphoto.jpg");
        }

        [RelayCommand]
        public async Task TakePhoto()
        {
            NetworkAccess accessType = Connectivity.Current.NetworkAccess;

            if (accessType == NetworkAccess.Internet)
            {
                await CaptureImageAsync();
            }
            else await _alertDialogService.ShowAlertAsync("No Internet", "Please connect to the internet to use this feature.");

        }

        public async Task CaptureImageAsync()
        {

            if (MediaPicker.Default.IsCaptureSupported)
            {
                FileResult photo = await MediaPicker.Default.CapturePhotoAsync();

                if (photo != null)
                {
                    

                    // save the file into local storage
                   // string localFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), _lastUnprocessedPhotoName);

                    using Stream sourceStream = await photo.OpenReadAsync();


                    var result = await _aiVision.ReadImage(sourceStream);

                    using (FileStream localFileStream = File.OpenWrite(_lastUnprocessedPhotoName))
                    {
                        sourceStream.Position = 0;
                        await sourceStream.CopyToAsync(localFileStream);
                    }

                    ImageCaption = result.Summary;

                    AnnotateImage(result);

                    await TextToSpeech.Default.SpeakAsync(ImageCaption);

                    if (result.DetectedTextGroupings != null && result.DetectedTextGroupings.Count > 0)
                    {
                        await TextToSpeech.Default.SpeakAsync("I see,");

                        foreach (var groupings in result.DetectedTextGroupings)
                        {
                            foreach (var line in groupings.GroupingLines)
                            {
                                AnnotateImage(line);
                                await TextToSpeech.Default.SpeakAsync(line.Summary);
                            }
                        }
                    }

                                        if (result.DetectedObjects != null && result.DetectedObjects.Count > 0)
                                        {
                                            await TextToSpeech.Default.SpeakAsync("I see,");

                                            foreach (var obj in result.DetectedObjects)
                                            {
                                                AnnotateImage(obj);
                                                await TextToSpeech.Default.SpeakAsync(obj.Summary);
                                            }
                                        }
                    
                    //   using FileStream localFileStream = File.OpenWrite(localFilePath);

                    //    await sourceStream.CopyToAsync(localFileStream);
                }
            }

            
        }

        private void AnnotateImage(VisionDetection detection)
        {

            try
            {
                var image = SKImage.FromEncodedData(_lastUnprocessedPhotoName);
                SKBitmap bmp = SKBitmap.FromImage(image);
                SKCanvas canvas = new(bmp);

                SKPaint paint = new SKPaint
                {
                    Style = SKPaintStyle.Stroke,
                    Color = SKColors.Red,
                    StrokeWidth = 2,
                    TextSize = 40
                };

                 _visionAnnotator.AnnotateOcrResult(detection, canvas, paint,true);

                if (File.Exists(_lastProcessedPhotoName))
                File.Delete(_lastProcessedPhotoName);

                /* using (SKFileWStream fs = new(_lastProcessedPhotoName))
                  {
                      if (!bmp.Encode(fs, SKEncodedImageFormat.Jpeg, quality: 85))
                          _alertDialogService.ShowAlertAsync("Error", "Did not encode");

                      fs.Flush();
                  }*/

                var memStream = new MemoryStream();
                bmp.Encode(memStream, SKEncodedImageFormat.Jpeg, quality: 85);
                memStream.Position = 0;
                AnalysedImage = ImageSource.FromStream(() => memStream);

                //var byteArray = File.ReadAllBytes(_lastProcessedPhotoName);
                //AnalysedImage = ImageSource.FromStream(() => new MemoryStream(byteArray));

            }
            catch (Exception ex)
            {
               _alertDialogService.ShowAlertAsync("Error", ex.Message); 
            }   
        }

        private void AnnotateImage(VisionText visionText)
        {

            try
            {
                var image = SKImage.FromEncodedData(_lastUnprocessedPhotoName);
                SKBitmap bmp = SKBitmap.FromImage(image);
                SKCanvas canvas = new(bmp);

                SKPaint paint = new SKPaint
                {
                    Style = SKPaintStyle.Stroke,
                    Color = SKColors.Red,
                    StrokeWidth = 2,
                    TextSize = 40
                };

                _visionAnnotator.AnnotateVisionText(visionText, canvas, paint, true);

                if (File.Exists(_lastProcessedPhotoName))
                    File.Delete(_lastProcessedPhotoName);

                /* using (SKFileWStream fs = new(_lastProcessedPhotoName))
                  {
                      if (!bmp.Encode(fs, SKEncodedImageFormat.Jpeg, quality: 85))
                          _alertDialogService.ShowAlertAsync("Error", "Did not encode");

                      fs.Flush();
                  }*/

                var memStream = new MemoryStream();
                bmp.Encode(memStream, SKEncodedImageFormat.Jpeg, quality: 85);
                memStream.Position = 0;
                AnalysedImage = ImageSource.FromStream(() => memStream);

                //var byteArray = File.ReadAllBytes(_lastProcessedPhotoName);
                //AnalysedImage = ImageSource.FromStream(() => new MemoryStream(byteArray));

            }
            catch (Exception ex)
            {
                _alertDialogService.ShowAlertAsync("Error", ex.Message);
            }
        }


        private void AnnotateImage(VisionObject visionObject)
        {

            try
            {
                var image = SKImage.FromEncodedData(_lastUnprocessedPhotoName);
                SKBitmap bmp = SKBitmap.FromImage(image);
                SKCanvas canvas = new(bmp);

                SKPaint paint = new SKPaint
                {
                    Style = SKPaintStyle.Stroke,
                    Color = SKColors.Red,
                    StrokeWidth = 2,
                    TextSize = 40
                };

                _visionAnnotator.AnnotateVisionObject(visionObject, canvas, paint,true);

              //  if (File.Exists(_lastProcessedPhotoName))
              //      File.Delete(_lastProcessedPhotoName);

                /*  using (SKFileWStream fs = new(_lastProcessedPhotoName))
                  {
                      if (!bmp.Encode(fs, SKEncodedImageFormat.Jpeg, quality: 85))
                          _alertDialogService.ShowAlertAsync("Error", "Did not encode");

                      fs.Flush();
                  }

                  var byteArray = File.ReadAllBytes(_lastProcessedPhotoName);
                  AnalysedImage = ImageSource.FromStream(() => new MemoryStream(byteArray));*/

                var memStream = new MemoryStream();
                bmp.Encode(memStream, SKEncodedImageFormat.Jpeg, quality: 85);
                memStream.Position = 0;
                AnalysedImage = ImageSource.FromStream(() => memStream);

            }
            catch (Exception ex)
            {
                _alertDialogService.ShowAlertAsync("Error", ex.Message);
            }
        }

    }
}
