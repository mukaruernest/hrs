using System;
using System.ComponentModel.DataAnnotations;

namespace hrs.api.Models;

public class LeaveHeaders
{
    [Key]
    public Guid Id { get; set; }
    public int LeaveId { get; set; }
    //public WorkerModel? Worker { get; set; }
    public int WorkerId { get; set; }
    public List<LeaveLines> LeaveLines { get; set; } = [];

}
