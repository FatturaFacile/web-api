// <copyright file="ConfirmPaymentBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="ConfirmPaymentBatchCommand"/> (Laravel "PaymentFactoryService::confirmBatch"): the payments still pending are
/// executed, which moves the money out of the bank account and settles the supplier invoices.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="outcomes">The outcome applier.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmPaymentBatchCommandHandler(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    PaymentBatchOutcomeApplier outcomes,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmPaymentBatchCommand, PaymentBatchDto>
{
    /// <summary>The status code recorded for a confirmation typed by hand.</summary>
    public const string ManualStatus = "MANUAL";

    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(ConfirmPaymentBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(ConfirmPaymentBatchCommand command, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(command.BatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        var payments = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        var pending = payments.Where(l => string.Equals(l.Status, PaymentLineStatuses.Pending, StringComparison.Ordinal)).Select(l => l.Id).ToHashSet();
        var valueDate = command.ValueDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var payload = JsonSerializer.Serialize(new { confirmed_by = currentUser.UserId });
        var outcome = new PaymentBankOutcome(command.BankReference.Value!, ManualStatus, valueDate, payload);
        await outcomes.ApplyAsync(batch, payments, pending, new Dictionary<Guid, PaymentLineRejection>(), outcome, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(batch, payments);
    }
}
