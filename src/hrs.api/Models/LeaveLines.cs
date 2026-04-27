using System;
using System.ComponentModel.DataAnnotations;

namespace hrs.api.Models;

public class LeaveLines
{
    [Key]
    public Guid Id { get; set; }
    public int LeaveHeaderId { get; set; }
    public int LeaveLineId { get; set; }
    public LeaveHeaders? LeaveHeader { get; set; }
    public DateOnly LeaveApplicationDate { get; set; }
    public String? LeaveType { get; set; }
    public DateOnly LeaveStartDate { get; set; }
    public DateOnly LeaveEndDate { get; set; }
    public TimeSpan LeaveDaysApplied { get; set; }

}
