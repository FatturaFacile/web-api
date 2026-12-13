// <copyright file="PushScanEventsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Handles <see cref="PushScanEventsCommand"/>: the events are applied in queue order, each on its own.
/// </summary>
/// <param name="engine">The engine.</param>
public sealed class PushScanEventsCommandHandler(ScanSyncEngine engine) : IRequestHandler<PushScanEventsCommand, ScanPushSummaryDto>
{
    /// <inheritdoc />
    public Task<ScanPushSummaryDto> Handle(PushScanEventsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScanPushSummaryDto> HandleCoreAsync(PushScanEventsCommand request, CancellationToken cancellationToken)
    {
        var results = new List<ScanSubmitResultDto>(request.Events!.Count);
        foreach (var input in request.Events.OrderBy(e => e.SequenceNumber).ThenBy(e => e.ScannedAt))
        {
            results.Add(await engine.SubmitAsync(input, offline: true, cancellationToken).ConfigureAwait(false));
        }

        var fresh = results.Where(r => !r.AlreadyProcessed).ToList();
        var conflicts = fresh.Count(r => string.Equals(r.Status, WmsScanSyncStatuses.Conflict, StringComparison.Ordinal));
        var automatic = fresh.Count(r => r.AutoResolution is not null);
        return new ScanPushSummaryDto(fresh.Count - conflicts - automatic, results.Count - fresh.Count, conflicts, automatic, results);
    }
}
