// <copyright file="VerifyScanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using FatturaFacile.Application.Wms.Scanning.Workflows;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Handles <see cref="VerifyScanCommand"/>: a refusal is an answer, not an error.
/// </summary>
/// <param name="workflows">The flows.</param>
/// <param name="support">The shared steps.</param>
/// <param name="writer">The feedback writer.</param>
/// <param name="recorder">The event log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyScanCommandHandler(
    IEnumerable<IScanWorkflow> workflows,
    ScanFlowSupport support,
    ScanFeedbackWriter writer,
    ScanEventRecorder recorder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyScanCommand, VerifiedScanDto>
{
    /// <inheritdoc />
    public Task<VerifiedScanDto> Handle(VerifyScanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VerifiedScanDto> HandleCoreAsync(VerifyScanCommand request, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        var data = request.Data;
        var workflow = workflows.First(w => string.Equals(w.Workflow, request.Workflow, StringComparison.Ordinal));
        var (decoded, resolution) = await support.ReadAsync(data.Scan, data.WarehouseId, cancellationToken).ConfigureAwait(false);
        ScanVerdict verdict;
        try
        {
            verdict = await workflow.VerifyAsync(data, decoded, resolution, cancellationToken).ConfigureAwait(false);
        }
        catch (ScanRefusedException refused)
        {
            verdict = refused.Verdict;
        }

        var outcome = await writer.OutcomeAsync(verdict, cancellationToken).ConfigureAwait(false);
        var context = new ScanEventContext(request.Workflow, "verify", started, data.Step, data.DeviceUid, data.WarehouseId);
        await recorder.RecordAsync(context, data.Scan!, outcome.Feedback, decoded, resolution.EntityType, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new VerifiedScanDto(outcome.Accepted, outcome.Feedback, outcome.Data, decoded, resolution);
    }
}
