// <copyright file="GetRebateSettlementProposalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Handles <see cref="GetRebateSettlementProposalQuery"/>.
/// </summary>
/// <param name="settlements">The settlements.</param>
/// <param name="reader">The presenter of proposals.</param>
public sealed class GetRebateSettlementProposalQueryHandler(IRepository<RebateSettlement> settlements, RebateProposalReader reader)
    : IRequestHandler<GetRebateSettlementProposalQuery, RebateSettlementDto>
{
    /// <inheritdoc/>
    public Task<RebateSettlementDto> Handle(GetRebateSettlementProposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateSettlementDto> HandleCoreAsync(GetRebateSettlementProposalQuery query, CancellationToken cancellationToken)
    {
        var settlement = await settlements.GetByIdAsync(query.SettlementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.SettlementNotFound();
        return await reader.PresentAsync(settlement, cancellationToken).ConfigureAwait(false);
    }
}
