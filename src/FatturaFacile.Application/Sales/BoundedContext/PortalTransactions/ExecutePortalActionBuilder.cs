// <copyright file="ExecutePortalActionBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;

/// <summary>
/// Builds a customer portal transaction (Laravel "ExecutePortalSelfServiceActionHandler"): an online payment settles at once and
/// lowers the exposure and the overdue balance of the dossier it names; a QR-bill download or a QR-bill payment gets a Swiss QR
/// reference; a support ticket opens.
/// </summary>
/// <param name="dossiers">The dossier repository.</param>
/// <param name="clock">The clock.</param>
public sealed class ExecutePortalActionBuilder(IRepository<SbcCustomerDossier> dossiers, IDateTimeProvider clock)
    : ISbcRecordBuilder<ExecutePortalActionCommand, SbcPortalTransaction>
{
    private const string OnlinePayment = "online_payment";
    private const string QrBillDownload = "qr_bill_download";
    private const string SupportTicket = "support_ticket";
    private const int PaymentReferenceLength = 10;

    /// <inheritdoc/>
    public Task<SbcPortalTransaction> BuildAsync(ExecutePortalActionCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private async Task<SbcPortalTransaction> BuildCoreAsync(ExecutePortalActionCommand command, CancellationToken cancellationToken)
    {
        var type = command.TransactionType.Value!;
        var provider = command.PaymentProvider.Value ?? PortalPaymentProviders.Twint;
        var currency = (command.Currency.Value ?? "CHF").ToUpperInvariant();
        var amount = SbcMoney.ToCents(SbcMoney.Normalize(command.Amount.Value ?? 0m));
        var online = string.Equals(type, OnlinePayment, StringComparison.Ordinal);
        var openBalance = 0m;
        if (online && command.DossierId.Value is { } dossierId && await dossiers.GetByIdAsync(dossierId, cancellationToken).ConfigureAwait(false) is { } dossier)
        {
            openBalance = dossier.ApplyPayment(amount);
            dossiers.Update(dossier);
        }

        var qr = string.Equals(provider, PortalPaymentProviders.QrBill, StringComparison.Ordinal) || string.Equals(type, QrBillDownload, StringComparison.Ordinal);
        return new SbcPortalTransaction
        {
            DossierId = command.DossierId.Value,
            DdtInvoiceId = command.DdtInvoiceId.Value,
            TransactionCode = command.TransactionCode.Value ?? SbcCodes.Next("PRT-", 6),
            TransactionType = type,
            PaymentProvider = provider,
            Amount = amount,
            Currency = currency,
            OpenBalanceAfter = SbcMoney.ToCents(openBalance),
            QrBillReference = qr ? FiscalIdentity.BuildSwissQrReference(SbcCodes.QrSeed()) : null,
            PaymentReference = online ? SbcCodes.Next(provider.ToUpperInvariant() + "-", PaymentReferenceLength) : null,
            SupportSubject = command.SupportSubject.Value,
            SupportStatus = string.Equals(type, SupportTicket, StringComparison.Ordinal) ? "open" : null,
            SettledAt = online ? clock.UtcNow : null,
        };
    }
}
