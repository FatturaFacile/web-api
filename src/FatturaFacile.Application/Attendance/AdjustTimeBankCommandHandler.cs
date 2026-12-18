// <copyright file="AdjustTimeBankCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="AdjustTimeBankCommand"/>.</summary>
/// <param name="directory">The employees.</param>
/// <param name="bank">The time bank.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
public sealed class AdjustTimeBankCommandHandler(AttendanceDirectory directory, AttendanceTimeBank bank, AttendanceViews views, TimeProvider clock)
    : IRequestHandler<AdjustTimeBankCommand, AttAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<AttAdjustmentDto> Handle(AdjustTimeBankCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttAdjustmentDto> HandleCoreAsync(AdjustTimeBankCommand request, CancellationToken cancellationToken)
    {
        _ = await directory.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var reason = request.Reason.Value!.Trim();
        if (reason.Length == 0)
        {
            throw AttErrors.AdjustmentReasonRequired();
        }

        var date = request.EntryDate.Or(fallback: null) ?? TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime);
        var posting = await bank.AdjustAsync(
            request.EmployeeId,
            request.Bucket.Or(fallback: null) ?? AttBuckets.Gleitzeit,
            request.Type.Or(fallback: null) ?? AttTransactionTypes.ManualAdjustment,
            request.MinutesDelta.Value!.Value,
            date,
            reason,
            request.Notes.Or(fallback: null),
            (request.ReferenceType.Or(fallback: null), request.ReferenceId.Or(fallback: null)),
            cancellationToken).ConfigureAwait(false);
        var ledger = await bank.LedgerAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return new AttAdjustmentDto { Transaction = views.Transaction(posting), Ledger = views.Ledger(ledger) };
    }
}
