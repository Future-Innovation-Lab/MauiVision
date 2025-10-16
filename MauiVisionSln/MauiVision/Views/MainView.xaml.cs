using MauiVision.ViewModels;

namespace MauiVision.Views
{
    public partial class MainView : ContentPage
    {
        public MainView(MainViewModel vm)
        {
            InitializeComponent();

            BindingContext = vm;
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();

            /*uint duration = 10 * 60 * 1000;
            await Task.WhenAll
            (
              CameraButton.RotateTo(307 * 360, duration)
            );*/

        }


    }

}
