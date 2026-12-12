// <copyright file="SubmitRebateSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Handles <see cref="SubmitRebateSettlementCommand"/> (Laravel "SettlementProposalService::submit"): draft to pending approval.
/// </summary>
/// <param name="settlements">The settlements.</param>
/// <param name="reader">The presenter of proposals.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitRebateSettlementCommandHandler(IRepository<RebateSettlement> settlements, RebateProposalReader reader, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitRebateSettlementCommand, RebateSettlementDto>
{
    private static readonly string[] From = [RebateSettlementStatuses.Draft];

    /// <inheritdoc/>
    public Task<RebateSettlementDto> Handle(SubmitRebateSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateSettlementDto> HandleCoreAsync(SubmitRebateSettlementCommand command, CancellationToken cancellationToken)
    {
        var settlement = await settlements.GetByIdAsync(command.SettlementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.SettlementNotFound();
        RebateSettlementGuard.Assert(settlement, From, command.Version);
        settlement.Submit(clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(settlement, cancellationToken).ConfigureAwait(false);
    }
}
