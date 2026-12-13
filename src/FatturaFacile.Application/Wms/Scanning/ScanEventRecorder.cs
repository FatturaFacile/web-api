// <copyright file="ScanEventRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Logs scans for the supervisor console. The caller saves.
/// </summary>
/// <param name="events">The events.</param>
/// <param name="devices">The devices.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ScanEventRecorder(
    IRepository<WmsScanEvent> events,
    IRepository<ScannerDevice> devices,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Adds the event of one scan.</summary>
    /// <param name="context">Where the scan came from.</param>
    /// <param name="raw">The text.</param>
    /// <param name="feedback">The feedback given.</param>
    /// <param name="decoded">The decoded scan.</param>
    /// <param name="resolvedType">The kind of record found.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(ScanEventContext context, string raw, ScanFeedbackDto feedback, DecodedScan? decoded, string? resolvedType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(raw);
        ArgumentNullException.ThrowIfNull(feedback);
        return RecordCoreAsync(context, raw, feedback, decoded, resolvedType, cancellationToken);
    }

    private async Task RecordCoreAsync(ScanEventContext context, string raw, ScanFeedbackDto feedback, DecodedScan? decoded, string? resolvedType, CancellationToken cancellationToken)
    {
        var uid = context.DeviceUid;
        var device = uid is null ? null : (await devices.ListAsync(d => d.DeviceUid == uid, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = new WmsScanEvent
        {
            DeviceId = device?.Id,
            WarehouseId = context.WarehouseId ?? device?.WarehouseId,
            UserId = currentUser.UserId,
            Workflow = context.Workflow,
            Step = context.Step,
            Operation = context.Operation,
            RawScan = raw.Length > 1000 ? raw[..1000] : raw,
            Symbology = decoded?.Symbology,
            ScanKind = decoded?.Kind,
            ResolvedType = resolvedType,
            Parsed = decoded is null ? null : JsonSerializer.Serialize(new { attributes = decoded.Attributes, errors = decoded.Errors, warnings = decoded.Warnings }),
            Signal = feedback.FeedbackSignal,
            ErrorCode = feedback.ErrorCode,
            Message = feedback.Message.Length > 500 ? feedback.Message[..500] : feedback.Message,
            LatencyMs = (int)Stopwatch.GetElapsedTime(context.StartedAt).TotalMilliseconds,
            ClientEventUuid = context.ClientEventUuid,
            ScannedAt = context.ScannedAt ?? clock.UtcNow,
        };
        await events.AddAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
