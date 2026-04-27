using System;
using System.ComponentModel.DataAnnotations;

namespace hrs.api.Models;

public class WorkerModel
{
    [Key]
    public Guid Id { get; set; }
    public int WorkerId { get; set; }
    public required string WorkerName { get; set; }
    public required string WorkerEmail { get; set; }
    public required string Gender { get; set; }
    public required bool IsDeleted { get; set; }
    public required string ImageUri { get; set; }
}
