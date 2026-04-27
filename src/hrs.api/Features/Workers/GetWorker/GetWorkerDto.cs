using System;

namespace hrs.api.Features.Workers.GetWorker;

public record GetWorkerDto
(
    string WorkerId,
    string WorkerName,
    string WorkerEmail,
    string Gender,
    string ImageUri
);
