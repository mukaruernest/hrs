using System;

namespace hrs.api.Shared.FileUpload;

public class FileUploadResult
{
    public Boolean IsSucess { get; set; } //was file upload a success
    public string? FileUrl { get; set; } //address of uploaded file 
    public string? ErrorMessage { get; set; } //
}
