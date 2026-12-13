// <copyright file="ResolveScanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Handles <see cref="ResolveScanCommand"/>.
/// </summary>
/// <param name="resolver">The resolver.</param>
/// <param name="writer">The feedback writer.</param>
/// <param name="recorder">The event log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveScanCommandHandler(ScanResolver resolver, ScanFeedbackWriter writer, ScanEventRecorder recorder, IUnitOfWork unitOfWork)
    : IRequestHandler<ResolveScanCommand, ResolvedScanDto>
{
    /// <inheritdoc />
    public Task<ResolvedScanDto> Handle(ResolveScanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ScanVerdict Judge(int decodeErrors, ScanResolution resolution)
    {
        return resolution.Expiry.Status switch
        {
            _ when !resolution.Resolved => ScanVerdict.Warning("not_found"),
            "expired" => new ScanVerdict(WmsScanSignals.Error, "expired", Parameters: ScanValues.Of(("date", resolution.Expiry.Date?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)))),
            "near_expiry" => ScanVerdict.Warning("near_expiry", parameters: ScanValues.Of(("days", resolution.Expiry.DaysLeft))),
            _ when decodeErrors > 0 => ScanVerdict.Warning("decode_issues", parameters: ScanValues.Of(("count", decodeErrors))),
            _ => ScanVerdict.Success("resolved"),
        };
    }

    private async Task<ResolvedScanDto> HandleCoreAsync(ResolveScanCommand request, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        var decoded = resolver.Decode(request.Scan!);
        var resolution = await resolver.ResolveAsync(decoded, request.WarehouseId, cancellationToken).ConfigureAwait(false);
        var feedback = await writer.WriteAsync(Judge(decoded.Errors.Count, resolution), cancellationToken).ConfigureAwait(false);
        var context = new ScanEventContext(WmsScanWorkflows.Lookup, "resolve", started, DeviceUid: request.DeviceUid, WarehouseId: request.WarehouseId);
        await recorder.RecordAsync(context, request.Scan!, feedback, decoded, resolution.EntityType, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ResolvedScanDto(decoded, resolution, feedback);
    }
}
