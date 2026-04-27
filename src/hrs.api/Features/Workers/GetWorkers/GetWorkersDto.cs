using System;

namespace hrs.api.Features.Workers.GetWorkers;

public record GetWorkersDto
(
     string WorkerId,
     string WorkerName,
     string WorkerEmail,
     string Gender,
     string ImageUri
);
