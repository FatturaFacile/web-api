// <copyright file="InitiateOpenBankingPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>
/// Handles <see cref="InitiateOpenBankingPaymentCommand"/> (Laravel "OpenBankingService::initiatePayment"): a supplier invoice waiting
/// for approval or rejected is refused.
/// </summary>
/// <param name="gateway">The provider.</param>
/// <param name="access">The consent access.</param>
/// <param name="payments">The payments.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InitiateOpenBankingPaymentCommandHandler(
    IOpenBankingGateway gateway,
    OpenBankingAccess access,
    IRepository<OpenBankingPayment> payments,
    IRepository<PassiveInvoice> invoices,
    IUnitOfWork unitOfWork)
    : IRequestHandler<InitiateOpenBankingPaymentCommand, OpenBankingPaymentDto>
{
    /// <inheritdoc/>
    public Task<OpenBankingPaymentDto> Handle(InitiateOpenBankingPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenBankingPaymentDto> HandleCoreAsync(InitiateOpenBankingPaymentCommand command, CancellationToken cancellationToken)
    {
        var consent = await access.FindAsync(command.ConsentId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var token = access.TokenOf(consent);
        if (command.PassiveInvoiceId.Value is { } invoiceId)
        {
            var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
                ?? throw new FieldRuleViolationException("validation_failed", "passive_invoice_id", "The selected passive invoice id is invalid.");
            if (invoice.IsPaymentBlocked)
            {
                throw OpenBankingErrors.InvoiceBlocked(invoice.InvoiceNumber);
            }
        }

        var amount = Math.Round(command.Amount.Value!.Value, 2, MidpointRounding.AwayFromZero);
        var payment = new OpenBankingPayment(consent.Id, consent.Iban, IbanChecks.Normalize(command.CreditorIban.Value), command.CreditorName.Value!, amount, command.Currency.Value!);
        payment.Describe(command.PassiveInvoiceId.Value, command.RemittanceInformation.Value);
        var order = new OpenBankingPaymentOrder(payment.DebtorIban, payment.CreditorIban, payment.CreditorName, payment.Amount, payment.Currency, payment.RemittanceInformation);
        var receipt = await gateway.InitiatePaymentAsync(token, order, cancellationToken).ConfigureAwait(false);
        payment.Accept(receipt.ExternalPaymentId, receipt.Status);
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OpenBankingPresenter.Present(payment);
    }
}
