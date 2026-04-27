using Azure.Core;
using Azure.Storage.Blobs;

namespace hrs.Api.Shared.FileUpload;
//This class takes care of registering both blobservice clients to talk to azure storage 
public static class FileUploadExtensions
{
    public static void AddFileUploader(this WebApplicationBuilder builder, TokenCredential credential)
    {
        builder.AddAzureBlobServiceClient("Blobs", settings =>
        {
            if(builder.Environment.IsProduction())
            {
                settings.Credential = credential;
            }
        });
        builder.Services.AddSingleton<FileUploader>();
    }
}
