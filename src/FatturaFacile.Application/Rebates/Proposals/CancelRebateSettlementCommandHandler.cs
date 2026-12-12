// <copyright file="CancelRebateSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Handles <see cref="CancelRebateSettlementCommand"/> (Laravel "SettlementProposalService::cancel"): a proposal that is not settled is
/// cancelled and its accruals are open again. The agreement takes its optimistic lock, like the proposal itself.
/// </summary>
/// <param name="settlements">The settlements.</param>
/// <param name="agreements">The agreements.</param>
/// <param name="accruals">The accruals.</param>
/// <param name="reader">The presenter of proposals.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelRebateSettlementCommandHandler(
    IRepository<RebateSettlement> settlements,
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrual> accruals,
    RebateProposalReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelRebateSettlementCommand, RebateSettlementDto>
{
    private static readonly string[] From = [RebateSettlementStatuses.Draft, RebateSettlementStatuses.PendingApproval, RebateSettlementStatuses.Approved];

    /// <inheritdoc/>
    public Task<RebateSettlementDto> Handle(CancelRebateSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateSettlementDto> HandleCoreAsync(CancelRebateSettlementCommand command, CancellationToken cancellationToken)
    {
        var settlement = await settlements.GetByIdAsync(command.SettlementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.SettlementNotFound();
        RebateSettlementGuard.Assert(settlement, From, command.Version);
        var agreement = await agreements.GetByIdAsync(settlement.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        var id = settlement.Id;
        foreach (var accrual in await accruals.ListAsync(a => a.SettlementId == id, cancellationToken).ConfigureAwait(false))
        {
            accrual.Reopen();
            accruals.Update(accrual);
        }

        agreement.TakeLock();
        settlement.Cancel(clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(settlement, cancellationToken).ConfigureAwait(false);
    }
}
