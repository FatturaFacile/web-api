// <copyright file="SettleRebateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Handles <see cref="SettleRebateCommand"/> (Laravel "RebateAccrualService::settle"): the open accruals are added up; a customer agreement
/// issues a credit note for the total at the VAT rate given, a supplier agreement records the claim. The accruals, and the contributions
/// they booked, become settled.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="accruals">The accruals.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="settlements">The settlements.</param>
/// <param name="issuer">The sales document issuer.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SettleRebateCommandHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrual> accruals,
    IRepository<RebateContribution> contributions,
    IRepository<RebateSettlement> settlements,
    InvoiceIssuer issuer,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<SettleRebateCommand, RebateSettlementDto>
{
    /// <inheritdoc/>
    public Task<RebateSettlementDto> Handle(SettleRebateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<RebateSettlementDto> HandleCoreAsync(SettleRebateCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        var id = agreement.Id;
        var open = await accruals.ListAsync(a => a.AgreementId == id && a.Status == RebateAccrualStatuses.Accrued, cancellationToken).ConfigureAwait(false);
        var amount = RebateTierCalculator.Round(open.Sum(a => a.RebateAmount));
        if (amount <= 0m)
        {
            throw RebateErrors.NothingToSettle();
        }

        var settledOn = command.SettledOn.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        Guid? creditNoteId = null;
        if (!agreement.IsPurchase)
        {
            var rate = command.TaxRate.Value ?? throw RebateErrors.TaxRateRequired();
            await issuer.EnsureRateAsync(agreement.Currency, settledOn, cancellationToken).ConfigureAwait(false);
            var note = command.Notes.Value ?? $"Rebate {agreement.Name} ({agreement.Code})";
            var line = new InvoiceLineDraft($"Rebate {agreement.Name} from {Day(agreement.StartsOn)} to {Day(agreement.EndsOn)}", 1m, amount, rate);
            var creditNote = await issuer.IssueAsync(agreement.ContactId, InvoiceTypes.CreditNote, settledOn, agreement.Currency, created => created.SetNotes(note), [line], cancellationToken).ConfigureAwait(false);
            creditNoteId = creditNote.Id;
        }

        var type = agreement.IsPurchase ? RebateSettlementTypes.SupplierClaim : RebateSettlementTypes.CreditNoteDraft;
        agreement.TakeLock();
        var settlement = new RebateSettlement(agreement.Id, amount, agreement.Currency, type, creditNoteId, settledOn, command.Notes.Value);
        settlement.AssignTenant(agreement.TenantId);
        await settlements.AddAsync(settlement, cancellationToken).ConfigureAwait(false);
        var accrualIds = open.Select(a => (Guid?)a.Id).ToList();
        foreach (var accrual in open)
        {
            accrual.Settle(settlement.Id);
            accruals.Update(accrual);
        }

        foreach (var contribution in await contributions.ListAsync(c => c.AgreementId == id && accrualIds.Contains(c.AccrualId), cancellationToken).ConfigureAwait(false))
        {
            contribution.Settle();
            contributions.Update(contribution);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RebatePresenter.Present(settlement, agreement, open);
    }
}
