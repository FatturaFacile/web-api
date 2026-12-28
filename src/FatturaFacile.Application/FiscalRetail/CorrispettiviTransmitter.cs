// <copyright file="CorrispettiviTransmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Hands committed documents and daily totals to the channel, outside any transaction. A transmission first claims its rows
/// (the version of the row makes a second claim fail), then writes the answer or the error back.
/// </summary>
/// <param name="gateway">The channel.</param>
/// <param name="documents">The documents.</param>
/// <param name="days">The daily rows.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CorrispettiviTransmitter(
    ICorrispettiviGateway gateway,
    IRepository<CommercialDocument> documents,
    IRepository<DailyCorrispettivo> days,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private static readonly TimeSpan StaleClaim = TimeSpan.FromMinutes(10);

    /// <summary>Sends one document, unless it is being sent or was already sent.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task TransmitDocumentAsync(Guid id, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (document is null || !CanSend(document.GatewayStatus, document.UpdatedAt))
        {
            return;
        }

        document.GatewayStatus = CorrispettiviGatewayStatuses.Transmitting;
        if (!await TrySaveAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var (answer, error) = await AttemptAsync(() => gateway.SendDocumentAsync(document, document.TransmissionKey ?? document.Id, cancellationToken)).ConfigureAwait(false);
        document.Gateway = gateway.Name;
        document.GatewayStatus = answer?.Status ?? CorrispettiviGatewayStatuses.Failed;
        document.GatewayReference = answer?.Reference ?? document.GatewayReference;
        document.GatewayError = error;
        _ = await TrySaveAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Tells whether a row may be sent: never sent, failed, or left in transmission by a stopped process.</summary>
    /// <param name="status">The gateway status.</param>
    /// <param name="updatedAt">When the row last changed.</param>
    /// <returns>Whether it may be sent.</returns>
    public bool CanSend(string status, DateTime? updatedAt) => status switch
    {
        CorrispettiviGatewayStatuses.Pending or CorrispettiviGatewayStatuses.Failed => true,
        CorrispettiviGatewayStatuses.Transmitting => updatedAt < clock.UtcNow - StaleClaim,
        _ => false,
    };

    /// <summary>Sends the closed totals of a day: its rows travel together, under one key.</summary>
    /// <param name="businessDate">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task TransmitDayAsync(DateOnly businessDate, CancellationToken cancellationToken)
    {
        var rows = new List<DailyCorrispettivo>();
        foreach (var found in await days.ListAsync(d => d.BusinessDate == businessDate, cancellationToken).ConfigureAwait(false))
        {
            rows.Add((await days.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false))!);
        }

        if (rows.Count == 0 || !rows.TrueForAll(r => CanSend(r.GatewayStatus, r.UpdatedAt)))
        {
            return;
        }

        rows.ForEach(r => r.GatewayStatus = CorrispettiviGatewayStatuses.Transmitting);
        if (!await TrySaveAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var key = rows[0].TransmissionKey ?? rows[0].Id;
        var (answer, error) = await AttemptAsync(() => gateway.SendDayAsync(businessDate, rows, key, cancellationToken)).ConfigureAwait(false);
        foreach (var row in rows)
        {
            row.Gateway = gateway.Name;
            row.GatewayStatus = answer?.Status ?? CorrispettiviGatewayStatuses.Failed;
            row.GatewayReference = answer?.Reference ?? row.GatewayReference;
            row.GatewayError = error;
        }

        _ = await TrySaveAsync(cancellationToken).ConfigureAwait(false);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The data is committed: any failure of the channel is recorded and can be retried.")]
    private static async Task<(CorrispettiviSubmission? Answer, string? Error)> AttemptAsync(Func<Task<CorrispettiviSubmission>> send)
    {
        try
        {
            return (await send().ConfigureAwait(false), null);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return (null, exception.Message[..Math.Min(exception.Message.Length, 500)]);
        }
    }

    private async Task<bool> TrySaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (ConflictException)
        {
            // Another request claimed the row first.
            return false;
        }
    }
}
