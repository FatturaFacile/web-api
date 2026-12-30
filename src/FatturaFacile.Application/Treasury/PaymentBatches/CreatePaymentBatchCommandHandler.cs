// <copyright file="CreatePaymentBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="CreatePaymentBatchCommand"/> (Laravel "CreatePaymentBatchAction"): the batch is a draft prepared by the caller,
/// who cannot approve it later.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="factory">The payment batch factory.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePaymentBatchCommandHandler(
    IRepository<BankAccount> bankAccounts,
    PaymentBatchFactory factory,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePaymentBatchCommand, PaymentBatchDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(CreatePaymentBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(CreatePaymentBatchCommand command, CancellationToken cancellationToken)
    {
        var accountId = command.BankAccountId.Value!.Value;
        // A closed account pays nothing, as for the payment proposals
        var account = (await bankAccounts.ListAsync(a => a.Id == accountId && a.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw TreasuryErrors.BankAccountNotFound();
        var executionDate = command.ExecutionDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var draft = new PaymentBatchDraft(account, command.BatchReference.Value, command.PaymentMethod.Value, Format: null, executionDate, command.Currency.Value?.ToUpperInvariant(), currentUser.UserId);
        var payments = command.Lines.Value!
            .Select(l => new PaymentLineDraft(
                RecipientType: null,
                RecipientId: null,
                l.RecipientName!,
                l.RecipientIban!,
                l.RecipientBic,
                l.Amount!.Value,
                l.Currency?.ToUpperInvariant(),
                l.RemittanceReference,
                StructuredCreditorRef: null,
                l.InvoiceId))
            .ToList();
        var created = await factory.CreateAsync(draft, payments, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(created.Batch, created.Lines);
    }
}
