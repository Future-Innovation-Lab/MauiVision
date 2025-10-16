namespace MauiVision.Configuration
{
    public class ApplicationSettings : ISettings
    {
        // TODO: Replace with your Azure AI Vision endpoint. Example: https://<your-resource-name>.cognitiveservices.azure.com/
        public string AzureAiVisionEndpoint { get => "<AZURE_VISION_ENDPOINT>"; }
        // TODO: Replace with your Azure AI Vision key or read from environment/secure storage.
        public string AzureAiVisionKey { get => "<AZURE_VISION_KEY>"; }


    }
}
