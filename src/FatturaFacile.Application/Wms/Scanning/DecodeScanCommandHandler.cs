// <copyright file="DecodeScanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Handles <see cref="DecodeScanCommand"/>.
/// </summary>
/// <param name="resolver">The resolver.</param>
/// <param name="writer">The feedback writer.</param>
/// <param name="recorder">The event log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecodeScanCommandHandler(ScanResolver resolver, ScanFeedbackWriter writer, ScanEventRecorder recorder, IUnitOfWork unitOfWork)
    : IRequestHandler<DecodeScanCommand, DecodedScan>
{
    /// <inheritdoc />
    public Task<DecodedScan> Handle(DecodeScanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DecodedScan> HandleCoreAsync(DecodeScanCommand request, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        var decoded = resolver.Decode(request.Scan!);
        var verdict = decoded.Errors.Count > 0
            ? ScanVerdict.Warning("decode_issues", parameters: ScanValues.Of(("count", decoded.Errors.Count)))
            : ScanVerdict.Success("decoded");
        var feedback = await writer.WriteAsync(verdict, cancellationToken).ConfigureAwait(false);
        var context = new ScanEventContext(WmsScanWorkflows.Lookup, "decode", started, DeviceUid: request.DeviceUid, WarehouseId: request.WarehouseId);
        await recorder.RecordAsync(context, request.Scan!, feedback, decoded, resolvedType: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return decoded;
    }
}
