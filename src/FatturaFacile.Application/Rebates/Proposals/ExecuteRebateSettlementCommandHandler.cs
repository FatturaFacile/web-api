// <copyright file="ExecuteRebateSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Runs;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Handles <see cref="ExecuteRebateSettlementCommand"/> (Laravel "SettlementProposalService::execute"): an approved proposal is executed
/// by the way it chose. A credit note request is only recorded; a charge invoice is issued to the supplier; a set-off adds the amount to
/// what was paid of the supplier invoice and, with a payables account, books it in the ledger. The accruals and the contributions they
/// booked become settled.
/// </summary>
/// <param name="settlements">The settlements.</param>
/// <param name="agreements">The agreements.</param>
/// <param name="accruals">The accruals.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="target">The finder of the payable of a set-off.</param>
/// <param name="issuer">The invoice issuer.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="reader">The presenter of proposals.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecuteRebateSettlementCommandHandler(
    IRepository<RebateSettlement> settlements,
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrual> accruals,
    IRepository<RebateContribution> contributions,
    RebateSetOffTarget target,
    InvoiceIssuer issuer,
    IRebateLedgerPoster ledger,
    RebateProposalReader reader,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<ExecuteRebateSettlementCommand, RebateSettlementDto>
{
    private static readonly string[] From = [RebateSettlementStatuses.Approved];

    /// <inheritdoc/>
    public Task<RebateSettlementDto> Handle(ExecuteRebateSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<RebateSettlementDto> HandleCoreAsync(ExecuteRebateSettlementCommand command, CancellationToken cancellationToken)
    {
        var settlement = await settlements.GetByIdAsync(command.SettlementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.SettlementNotFound();
        RebateSettlementGuard.Assert(settlement, From, command.Version);
        var agreement = await agreements.GetByIdAsync(settlement.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        var on = command.ExecutedOn.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        Guid? documentId = null;
        decimal? setOffAmount = null;
        Guid? journalId = null;
        if (string.Equals(settlement.ExecutionMode, RebateExecutionModes.ChargeInvoice, StringComparison.Ordinal))
        {
            documentId = await IssueChargeAsync(settlement, agreement, on, cancellationToken).ConfigureAwait(false);
        }
        else if (string.Equals(settlement.ExecutionMode, RebateExecutionModes.ApSetOff, StringComparison.Ordinal))
        {
            (setOffAmount, journalId) = await SetOffAsync(settlement, agreement, command, on, cancellationToken).ConfigureAwait(false);
        }

        agreement.TakeLock();
        settlement.Execute(on, documentId, setOffAmount, journalId);
        var id = settlement.Id;
        var proposed = await accruals.ListAsync(a => a.SettlementId == id, cancellationToken).ConfigureAwait(false);
        foreach (var accrual in proposed)
        {
            accrual.Settle(id);
            accruals.Update(accrual);
        }

        var accrualIds = proposed.Select(a => (Guid?)a.Id).ToList();
        foreach (var contribution in await contributions.ListAsync(c => accrualIds.Contains(c.AccrualId), cancellationToken).ConfigureAwait(false))
        {
            contribution.Settle();
            contributions.Update(contribution);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(settlement, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> IssueChargeAsync(RebateSettlement settlement, RebateAgreement agreement, DateOnly on, CancellationToken cancellationToken)
    {
        await issuer.EnsureRateAsync(settlement.Currency, on, cancellationToken).ConfigureAwait(false);
        var note = settlement.Notes ?? $"Supplier rebate {agreement.Name} ({agreement.Code})";
        var line = new InvoiceLineDraft($"Supplier rebate {agreement.Name}, period {Day(agreement.StartsOn)} to {Day(agreement.EndsOn)}", 1m, settlement.Amount, settlement.TaxRate ?? 0m);
        var invoice = await issuer.IssueAsync(agreement.ContactId, InvoiceTypes.Standard, on, settlement.Currency, created => created.SetNotes(note), [line], cancellationToken).ConfigureAwait(false);
        return invoice.Id;
    }

    private async Task<(decimal? SetOff, Guid? Journal)> SetOffAsync(RebateSettlement settlement, RebateAgreement agreement, ExecuteRebateSettlementCommand command, DateOnly on, CancellationToken cancellationToken)
    {
        var gross = settlement.GrossAmount ?? settlement.Amount;
        var invoice = await target.FindAsync(agreement, settlement.PassiveInvoiceId, gross, cancellationToken).ConfigureAwait(false);
        invoice.ApplyPaid(invoice.TotalPaid + gross);
        Guid? journalId = null;
        if (command.PayablesAccountId.Value is { } payables && agreement.AccrualAccountId is not null)
        {
            var tax = settlement.TaxAmount ?? 0m;
            if (tax > 0m && command.VatAccountId.Value is null)
            {
                throw RebateErrors.SettlementVatAccountRequired();
            }

            var description = $"Rebate {agreement.Code} set off against invoice {invoice.InvoiceNumber}";
            journalId = await ledger.PostSetOffAsync(settlement, agreement, on, payables, command.VatAccountId.Value, description, cancellationToken).ConfigureAwait(false);
        }

        return (gross, journalId);
    }
}
