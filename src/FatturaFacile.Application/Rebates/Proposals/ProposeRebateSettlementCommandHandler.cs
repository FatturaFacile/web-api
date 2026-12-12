// <copyright file="ProposeRebateSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Handles <see cref="ProposeRebateSettlementCommand"/> (Laravel "SettlementProposalService::propose"). The open accruals of the agreement
/// become part of a draft proposal; the agreement takes its optimistic lock, so two simultaneous proposals (or a proposal and a calculation)
/// cannot both be saved.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="accruals">The accruals.</param>
/// <param name="settlements">The settlements.</param>
/// <param name="builder">The builder of the breakdown.</param>
/// <param name="target">The finder of the payable of a set-off.</param>
/// <param name="reader">The presenter of proposals.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProposeRebateSettlementCommandHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrual> accruals,
    IRepository<RebateSettlement> settlements,
    RebateProposalLineBuilder builder,
    RebateSetOffTarget target,
    RebateProposalReader reader,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<ProposeRebateSettlementCommand, RebateSettlementDto>
{
    /// <inheritdoc/>
    public Task<RebateSettlementDto> Handle(ProposeRebateSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateSettlementDto> HandleCoreAsync(ProposeRebateSettlementCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        if (!agreement.IsPurchase)
        {
            throw RebateErrors.SettlementPurchaseOnly();
        }

        var mode = command.ExecutionMode.Value!;
        var rate = command.TaxRate.Value is { } given ? RebateTierCalculator.Round(given) : (decimal?)null;
        var setOff = string.Equals(mode, RebateExecutionModes.ApSetOff, StringComparison.Ordinal);
        if (rate is null && !setOff)
        {
            throw RebateErrors.TaxRateRequired();
        }

        var id = agreement.Id;
        var open = await accruals.ListAsync(a => a.AgreementId == id && a.Status == RebateAccrualStatuses.Accrued, cancellationToken).ConfigureAwait(false);
        var amount = RebateTierCalculator.Round(open.Sum(a => a.RebateAmount));
        if (amount <= 0m)
        {
            throw RebateErrors.NothingToSettle();
        }

        var tax = RebateTierCalculator.Round(amount * (rate ?? 0m) / 100m);
        if (setOff)
        {
            _ = await target.FindAsync(agreement, command.PassiveInvoiceId.Value, RebateTierCalculator.Round(amount + tax), cancellationToken).ConfigureAwait(false);
        }

        agreement.TakeLock();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var proposal = RebateSettlement.Propose(agreement.Id, new RebateProposalTerms(amount, rate, tax, agreement.Currency, mode, command.PassiveInvoiceId.Value, today), command.Notes.Value);
        proposal.AssignTenant(agreement.TenantId);
        await settlements.AddAsync(proposal, cancellationToken).ConfigureAwait(false);
        foreach (var accrual in open)
        {
            accrual.Propose(proposal.Id);
            accruals.Update(accrual);
        }

        _ = await builder.BuildAsync(proposal, agreement, open, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(proposal, cancellationToken).ConfigureAwait(false);
    }
}
