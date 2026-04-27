
using System;
using System.ComponentModel.DataAnnotations;

namespace hrs.api.Features.Workers;

public record AddWorkerDto
(

    //[Required] int WorkerId,
    [Required] string WorkerName,
    [EmailAddress] string WorkerEmail,
    [Range(1, 100)] string Gender
)
{
    public IFormFile? ImageFile { get; set; }
}


