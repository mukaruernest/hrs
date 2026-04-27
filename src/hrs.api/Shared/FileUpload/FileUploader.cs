// using System;
// using Azure.Storage.Blobs;
// using Azure.Storage.Blobs.Models;
// using hrs.api.Shared.FileUpload;

// namespace hrs.api.Shared.Authorization;

// public class FileUploader(BlobServiceClient blobServiceClient)
// {
//     public async Task<FileUploadResult> UploadFileAsync(IFormFile file, string folder)
//     {
//         var result = new FileUploadResult();

//         if (file == null || file.Length == 0)
//         {
//             result.IsSucess = false;
//             result.ErrorMessage = "No File Uploaded";
//             return result;
//         }

//         if (file.Length > 10 * 1024 * 1024)
//         {
//             result.IsSucess = false;
//             result.ErrorMessage = "File Uploaded is too large";
//             return result;

//         }

//         var permittedExtension = new[] { ".jpg", ".jpeg", ".png", ".PNG" };

//         //Get file path
//         var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

//         if (string.IsNullOrEmpty(fileExtension) || !permittedExtension.Contains(fileExtension))
//         {
//             result.IsSucess = false;
//             result.ErrorMessage = "Invalid file type";
//             return result;
//         }

//         //Create a container if it does not exist
//         var containerClient = blobServiceClient.GetBlobContainerClient(folder);
//         await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

//         //Calculate safefile name so that all names are unique
//         var safeFileName = $"{Guid.NewGuid()}{fileExtension}";

//         //Delete blob if it already exist
//         var blobClient = containerClient.GetBlobClient(safeFileName);
//         await blobClient.DeleteIfExistsAsync();

//         //upload blob into azure storage
//         using var fileStream = file.OpenReadStream();
//         await blobClient.UploadAsync(
//             fileStream,
//             new BlobHttpHeaders { ContentType = file.ContentType }
//         );


//         //return file uri
//         result.IsSucess = true;
//         result.FileUrl = blobClient.Uri.ToString();
//         return result;

//     }
// }
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using hrs.api.Shared.FileUpload;

namespace hrs.Api.Shared.FileUpload;

public class FileUploader(BlobServiceClient blobServiceClient)
{
    public async Task<FileUploadResult> UploadFileAsync(
        IFormFile file /*meant for a small file*/,
        string folder)
    {
        var result = new FileUploadResult(); //return object

        //validations
        if (file == null || file.Length == 0)
        {
            result.IsSucess = false;
            result.ErrorMessage = "No file uploaded";
            return result;
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            result.IsSucess = false;
            result.ErrorMessage = "File is too large.";
            return result;
        }

        var permittedExtensions = new[] { ".jpg", ".jpeg", ".png" }; //ensure we are not receiving files like executables
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (
            string.IsNullOrEmpty(fileExtension)
            || !permittedExtensions.Contains(fileExtension))
        {
            result.IsSucess = false;
            result.ErrorMessage = "Invalid file type.";
            return result;
        }

        var containerClient = blobServiceClient.GetBlobContainerClient(folder);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

        var safeFileName = $"{Guid.NewGuid()}{fileExtension}";

        var blobClient = containerClient.GetBlobClient(safeFileName);
        await blobClient.DeleteIfExistsAsync();

        using var fileStream = file.OpenReadStream();
        await blobClient.UploadAsync(
            fileStream,
            new BlobHttpHeaders { ContentType = file.ContentType }
        );

        result.IsSucess = true;
        result.FileUrl = blobClient.Uri.ToString();
        return result;
    }
}
