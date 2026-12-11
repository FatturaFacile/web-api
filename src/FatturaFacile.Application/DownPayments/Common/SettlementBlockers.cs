// <copyright file="SettlementBlockers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What stops the settlement of a chain: open pro-forma requests and earnest money still held (it must be imputed, forfeited or
/// refunded).
/// </summary>
/// <param name="links">The links.</param>
/// <param name="deposits">The deposits.</param>
public sealed class SettlementBlockers(IRepository<DownPaymentLink> links, IRepository<EarnestAndSecurityDeposit> deposits)
{
    /// <summary>Lists what stops the settlement.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The blockers.</returns>
    public async Task<IReadOnlyList<SettlementBlocker>> ListAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        var proformas = await links.ListAsync(l => l.ChainId == chain.Id && l.LinkType == LinkTypes.ProformaAdvanceRequest && l.Status == LinkStatuses.Open, cancellationToken).ConfigureAwait(false);
        var held = await deposits.ListAsync(
            d => d.ChainId == chain.Id && d.DepositType == DepositTypes.EarnestMoney && (d.Status == DepositStatuses.HeldActive || d.Status == DepositStatuses.IssuedUnpaid),
            cancellationToken).ConfigureAwait(false);
        return [.. proformas.Select(l => new SettlementBlocker("open_proforma", l.Id)), .. held.Select(d => new SettlementBlocker("held_earnest_money", d.Id))];
    }

    /// <summary>Refuses the settlement while pro-forma requests are open or earnest money is held.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when nothing blocks.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">Something blocks the settlement.</exception>
    public async Task AssertNoneAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        var blockers = await ListAsync(chain, cancellationToken).ConfigureAwait(false);
        if (blockers.Any(b => string.Equals(b.Code, "open_proforma", StringComparison.Ordinal)))
        {
            throw DownPaymentErrors.OpenProformas();
        }

        if (blockers.Count > 0)
        {
            throw DownPaymentErrors.HeldEarnestMoney();
        }
    }
}
