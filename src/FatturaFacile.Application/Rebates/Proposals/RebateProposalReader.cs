// <copyright file="RebateProposalReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Presents a settlement proposal with its agreement in brief, its breakdown and its accruals (Laravel "SettlementResource" with the
/// "agreement", "lines" and "accruals" relations loaded).
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="lines">The rows of the settlements.</param>
/// <param name="accruals">The accruals.</param>
public sealed class RebateProposalReader(IRepository<RebateAgreement> agreements, IRepository<RebateSettlementLine> lines, IRepository<RebateAccrual> accruals)
{
    /// <summary>Presents a settlement with everything that belongs to it.</summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement as the API shows it.</returns>
    public Task<RebateSettlementDto> PresentAsync(RebateSettlement settlement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return PresentCoreAsync(settlement, cancellationToken);
    }

    private async Task<RebateSettlementDto> PresentCoreAsync(RebateSettlement settlement, CancellationToken cancellationToken)
    {
        var id = settlement.Id;
        var agreement = await agreements.GetByIdAsync(settlement.AgreementId, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.SettlementId == id, cancellationToken).ConfigureAwait(false);
        var settled = await accruals.ListAsync(a => a.SettlementId == id, cancellationToken).ConfigureAwait(false);
        return RebatePresenter.Present(settlement, agreement, settled, rows);
    }
}
