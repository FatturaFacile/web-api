// <copyright file="ApproveRebateSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Handles <see cref="ApproveRebateSettlementCommand"/> (Laravel "SettlementProposalService::approve"): pending approval to approved, with
/// the user who approved.
/// </summary>
/// <param name="settlements">The settlements.</param>
/// <param name="reader">The presenter of proposals.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveRebateSettlementCommandHandler(IRepository<RebateSettlement> settlements, RebateProposalReader reader, ICurrentUserService user, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveRebateSettlementCommand, RebateSettlementDto>
{
    private static readonly string[] From = [RebateSettlementStatuses.PendingApproval];

    /// <inheritdoc/>
    public Task<RebateSettlementDto> Handle(ApproveRebateSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateSettlementDto> HandleCoreAsync(ApproveRebateSettlementCommand command, CancellationToken cancellationToken)
    {
        var settlement = await settlements.GetByIdAsync(command.SettlementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.SettlementNotFound();
        RebateSettlementGuard.Assert(settlement, From, command.Version);
        settlement.Approve(user.UserId, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(settlement, cancellationToken).ConfigureAwait(false);
    }
}
