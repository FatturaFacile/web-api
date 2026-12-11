// <copyright file="DepositService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Earnest money (caparra confirmatoria, Art. 1385 c.c. / Art. 158 CO) and security deposits (deposito cauzionale): receipt outside the
/// VAT scope, the liability posting and the three ways out (imputation to the price, forfeiture on breach, refund single or double)
/// (Laravel "DepositService"). Receipt: Dr bank or cash / Cr deposits received. No VAT account and no revenue account is ever touched
/// until the deposit is imputed to the price, which turns it into an advance invoice settled with the deposit.
/// </summary>
/// <param name="deposits">The deposits.</param>
/// <param name="links">The links.</param>
/// <param name="installments">The installments.</param>
/// <param name="ledger">The analytical ledger of the chain.</param>
/// <param name="journal">The ledger entries of the deposits.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="imputation">The imputation to the price.</param>
public sealed class DepositService(
    IRepository<EarnestAndSecurityDeposit> deposits,
    IRepository<DownPaymentLink> links,
    IRepository<DownPaymentInstallment> installments,
    ChainLedger ledger,
    DepositJournal journal,
    IDocumentSequence sequence,
    DepositImputation imputation)
{
    /// <summary>Italian virtual stamp duty on a receipt above this amount (Art. 13 Tariffa DPR 642/72).</summary>
    public const decimal StampDutyThreshold = 77.47m;

    /// <summary>The virtual stamp duty of a receipt.</summary>
    public const decimal StampDutyAmount = 2.00m;

    /// <summary>The VAT exemption code of a deposit in Italy (Art. 15 DPR 633/72).</summary>
    public const string ExemptionItaly = "N1";

    /// <summary>The VAT exemption code of a deposit in Switzerland.</summary>
    public const string ExemptionSwitzerland = "OUT_OF_SCOPE";

    /// <summary>
    /// Issues the receipt of a deposit. With a payment date the money is in and the liability is posted at once; without it the receipt
    /// waits for the payment.
    /// </summary>
    /// <param name="chain">The chain.</param>
    /// <param name="installment">The installment that asked for the deposit.</param>
    /// <param name="request">The receipt.</param>
    /// <param name="today">Today on the calendar of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deposit.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The chain is closed or the amount is not valid.</exception>
    public Task<EarnestAndSecurityDeposit> IssueReceiptAsync(DownPaymentChain chain, DownPaymentInstallment? installment, DepositReceiptRequest request, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(request);
        return IssueReceiptCoreAsync(chain, installment, request, today, cancellationToken);
    }

    /// <summary>The payment of a receipt came in: the deposit is held and its liability is posted.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="paymentDate">The day the money came in.</param>
    /// <param name="paymentAccount">The account the money moves on, or <see langword="null"/> to keep the one of the receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting deposit.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The deposit was already collected.</exception>
    public Task<EarnestAndSecurityDeposit> ConfirmPaymentAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly paymentDate, string? paymentAccount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deposit);
        return ConfirmPaymentCoreAsync(chain, deposit, paymentDate, paymentAccount, cancellationToken);
    }

    /// <summary>Resolves a held deposit in one of its three legal ways.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="request">The way out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting deposit.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The deposit is not held or the way out does not apply to it.</exception>
    public Task<EarnestAndSecurityDeposit> ResolveAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DepositResolutionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deposit);
        ArgumentNullException.ThrowIfNull(request);
        return ResolveCoreAsync(chain, deposit, request, cancellationToken);
    }

    /// <summary>Gets the accounting of each way out, for the preview of the resolution wizard: the lines it will post.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="resolution">The way out.</param>
    /// <param name="doubled">Whether a refund pays back the double.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    public Task<DepositResolutionPreviewDto> PreviewAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, string resolution, bool doubled, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deposit);
        return PreviewCoreAsync(chain, deposit, resolution, doubled, cancellationToken);
    }

    private async Task CollectAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly paymentDate, CancellationToken cancellationToken)
    {
        var entry = await journal.CollectAsync(chain, deposit, paymentDate, cancellationToken).ConfigureAwait(false);
        deposit.MarkCollected(paymentDate, entry);
        await SetLinkStatusAsync(chain, deposit, LinkStatuses.Issued, cancellationToken).ConfigureAwait(false);
        if (deposit.InstallmentId is { } installmentId)
        {
            foreach (var installment in await installments.ListAsync(i => i.Id == installmentId, cancellationToken).ConfigureAwait(false))
            {
                installment.ChangeStatus(InstallmentStatuses.Paid);
            }
        }
    }

    private async Task ForfeitAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, CancellationToken cancellationToken)
    {
        var entry = await journal.ForfeitAsync(chain, deposit, date, cancellationToken).ConfigureAwait(false);
        deposit.Release(DepositStatuses.ForfeitedOnBreach, entry, 0m, convertedInvoiceId: null);
        await SetInstallmentAsync(deposit, InstallmentStatuses.Forfeited, cancellationToken).ConfigureAwait(false);
    }

    private async Task RefundAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DepositResolutionRequest request, CancellationToken cancellationToken)
    {
        if (request.Doubled && !string.Equals(deposit.DepositType, DepositTypes.EarnestMoney, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.DoubleRefundOnlyForEarnestMoney();
        }

        var account = request.PaymentAccount ?? deposit.PaymentAccount;
        var entry = await journal.RefundAsync(chain, deposit, request.Date, request.Doubled, account, cancellationToken).ConfigureAwait(false);
        deposit.Release(request.Doubled ? DepositStatuses.RefundedDoubleArt1385 : DepositStatuses.RefundedSingle, entry, request.Doubled ? deposit.Amount : 0m, convertedInvoiceId: null);
        await SetInstallmentAsync(deposit, InstallmentStatuses.Refunded, cancellationToken).ConfigureAwait(false);
    }

    private async Task SetInstallmentAsync(EarnestAndSecurityDeposit deposit, string status, CancellationToken cancellationToken)
    {
        if (deposit.InstallmentId is not { } installmentId)
        {
            return;
        }

        foreach (var installment in await installments.ListAsync(i => i.Id == installmentId, cancellationToken).ConfigureAwait(false))
        {
            installment.ChangeStatus(status);
        }
    }

    private async Task SetLinkStatusAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, string status, CancellationToken cancellationToken)
    {
        foreach (var link in await links.ListAsync(l => l.ChainId == chain.Id && l.DocumentId == deposit.Id, cancellationToken).ConfigureAwait(false))
        {
            link.ChangeStatus(status);
        }
    }

    private async Task<EarnestAndSecurityDeposit> IssueReceiptCoreAsync(DownPaymentChain chain, DownPaymentInstallment? installment, DepositReceiptRequest request, DateOnly today, CancellationToken cancellationToken)
    {
        if (ChainStatuses.IsClosed(chain.Status))
        {
            throw DownPaymentErrors.ChainClosed();
        }

        var amount = DocumentTotalsCalculator.Round(request.Amount);
        if (amount <= 0m)
        {
            throw DownPaymentErrors.DepositAmountInvalid();
        }

        var issueDate = request.IssueDate ?? request.PaymentDate ?? today;
        var italian = !string.Equals(chain.Jurisdiction, DownPaymentChain.JurisdictionSwitzerland, StringComparison.Ordinal);
        var stamp = italian && amount > StampDutyThreshold;
        var number = await sequence.NextAsync(DocumentTypes.DepositReceipt, issueDate.Year, cancellationToken).ConfigureAwait(false);
        var deposit = new EarnestAndSecurityDeposit(chain.Id, request.DepositType, number.Number, issueDate, amount, chain.Currency);
        deposit.Describe(installment?.Id, string.Equals(request.PaymentAccount, PaymentAccounts.Cash, StringComparison.Ordinal) ? PaymentAccounts.Cash : PaymentAccounts.Bank, request.Notes);
        deposit.SetFiscalTreatment(italian ? ExemptionItaly : ExemptionSwitzerland, stamp, stamp ? StampDutyAmount : 0m);
        await deposits.AddAsync(deposit, cancellationToken).ConfigureAwait(false);

        var link = new DownPaymentLink(chain.Id, chain.SourceType, chain.SourceId, string.Equals(request.DepositType, DepositTypes.EarnestMoney, StringComparison.Ordinal) ? LinkTypes.EarnestMoneyDeposit : LinkTypes.SecurityDeposit, LinkStatuses.Open);
        link.SetDocument(deposit.Id, deposit.ReceiptNumber, issueDate);
        link.SetOrigin(installment?.Id, parentLinkId: null);
        link.SetAmounts(amount, 0m, amount);
        await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        installment?.Link(InstallmentStatuses.Requested, deposit.Id, invoiceId: null);

        if (request.PaymentDate is { } paymentDate)
        {
            await CollectAsync(chain, deposit, paymentDate, cancellationToken).ConfigureAwait(false);
            link.ChangeStatus(LinkStatuses.Issued);
        }

        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return deposit;
    }

    private async Task<EarnestAndSecurityDeposit> ConfirmPaymentCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly paymentDate, string? paymentAccount, CancellationToken cancellationToken)
    {
        if (!string.Equals(deposit.Status, DepositStatuses.IssuedUnpaid, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.DepositAlreadyCollected();
        }

        if (paymentAccount is not null)
        {
            deposit.ChangePaymentAccount(string.Equals(paymentAccount, PaymentAccounts.Cash, StringComparison.Ordinal) ? PaymentAccounts.Cash : PaymentAccounts.Bank);
        }

        await CollectAsync(chain, deposit, paymentDate, cancellationToken).ConfigureAwait(false);
        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return deposit;
    }

    private async Task<EarnestAndSecurityDeposit> ResolveCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DepositResolutionRequest request, CancellationToken cancellationToken)
    {
        if (!string.Equals(deposit.Status, DepositStatuses.HeldActive, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.DepositNotHeld();
        }

        switch (request.Resolution)
        {
            case DepositResolutions.ImputeToPrice:
                await imputation.ImputeAsync(chain, deposit, request.Date, cancellationToken).ConfigureAwait(false);
                break;
            case DepositResolutions.ForfeitBreach:
                await ForfeitAsync(chain, deposit, request.Date, cancellationToken).ConfigureAwait(false);
                break;
            default:
                await RefundAsync(chain, deposit, request, cancellationToken).ConfigureAwait(false);
                break;
        }

        deposit.Resolve(request.Resolution, request.Date, request.Notes);
        await SetLinkStatusAsync(chain, deposit, string.Equals(request.Resolution, DepositResolutions.ImputeToPrice, StringComparison.Ordinal) ? LinkStatuses.Converted : LinkStatuses.Settled, cancellationToken).ConfigureAwait(false);
        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return deposit;
    }

    private async Task<DepositResolutionPreviewDto> PreviewCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, string resolution, bool doubled, CancellationToken cancellationToken)
    {
        var amount = deposit.Amount;
        const string Held = "deposits_received";
        List<JournalPreviewLineDto> lines;
        switch (resolution)
        {
            case DepositResolutions.ImputeToPrice:
                var row = await imputation.PlanAsync(chain, amount, cancellationToken).ConfigureAwait(false);
                lines =
                [
                    new("receivables", row.AmountGross, 0m),
                    new("customer_advances", 0m, row.AmountNet),
                    new("output_vat", 0m, row.AmountVat),
                    new(Held, amount, 0m),
                    new("receivables", 0m, amount),
                ];
                break;
            case DepositResolutions.ForfeitBreach:
                lines = [new(Held, amount, 0m), new("forfeited_deposits_income", 0m, amount)];
                break;
            default:
                lines = doubled
                    ? [new(Held, amount, 0m), new("deposit_penalties", amount, 0m), new(deposit.PaymentAccount, 0m, DocumentTotalsCalculator.Round(amount * 2m))]
                    : [new(Held, amount, 0m), new(deposit.PaymentAccount, 0m, amount)];
                break;
        }

        return new DepositResolutionPreviewDto(resolution, string.Equals(resolution, DepositResolutions.ImputeToPrice, StringComparison.Ordinal), lines, doubled && string.Equals(resolution, DepositResolutions.Refund, StringComparison.Ordinal) ? amount : 0m);
    }
}
