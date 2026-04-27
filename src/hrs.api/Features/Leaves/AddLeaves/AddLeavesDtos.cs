using System;

namespace hrs.api.Features.Leaves.UpsertLeaves;

public record class AddLeavesDtos(

    int WorkerId,
    IEnumerable<AddLeaveLinesDto> Leaves);

public record class AddLeaveLinesDto(

    DateOnly LeaveApplicationDate,
    String LeaveType,
    DateOnly LeaveStartDate,
    DateOnly LeaveEndDate

);
