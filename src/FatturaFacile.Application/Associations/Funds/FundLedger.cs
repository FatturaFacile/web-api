// <copyright file="FundLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>What came in for each fund (money donations and allocations) and what was released from it.</summary>
/// <param name="funds">The funds.</param>
/// <param name="movements">The movements.</param>
/// <param name="donations">The donations.</param>
public sealed class FundLedger(
    IRepository<AssociationFundProject> funds,
    IRepository<AssociationFundMovement> movements,
    IRepository<AssociationDonation> donations)
{
    /// <summary>Gets a tracked fund.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked fund.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The fund does not exist.</exception>
    public async Task<AssociationFundProject> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await funds.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AssociationErrors.NotFound("Fund not found.");

    /// <summary>The balance of a fund over all time.</summary>
    /// <param name="fundId">The fund.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    public async Task<decimal> BalanceAsync(Guid fundId, CancellationToken cancellationToken)
    {
        var gifts = await donations.ListAsync(d => d.FundProjectId == fundId && d.Kind == "money" && d.Status == "recorded", cancellationToken).ConfigureAwait(false);
        var rows = await movements.ListAsync(m => m.FundProjectId == fundId, cancellationToken).ConfigureAwait(false);
        return gifts.Sum(d => d.Amount) + rows.Sum(m => string.Equals(m.Direction, FundTypes.Outflow, StringComparison.Ordinal) ? -m.Amount : m.Amount);
    }

    /// <summary>Income, releases and balance of every fund up to a day, the unrestricted fund first.</summary>
    /// <param name="until">The last day; all time when null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balances.</returns>
    public async Task<FundBalancesDto> BalancesAsync(DateOnly? until, CancellationToken cancellationToken)
    {
        var last = until ?? DateOnly.MaxValue;
        var gifts = (await donations.ListAsync(d => d.Kind == "money" && d.Status == "recorded" && d.ReceivedOn <= last, cancellationToken).ConfigureAwait(false))
            .ToLookup(d => d.FundProjectId);
        var rows = (await movements.ListAsync(m => m.MovedOn <= last, cancellationToken).ConfigureAwait(false)).ToLookup(m => m.FundProjectId);
        var projects = (await funds.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).OrderBy(f => f.Code, StringComparer.Ordinal);

        var free = gifts[null].Sum(d => d.Amount);
        List<FundBalanceDto> result =
        [
            new FundBalanceDto(Id: null, "FREE", Name: null, FundTypes.Unrestricted, IsActive: true, TargetAmount: null, free, Released: 0m, free, ProgressPercent: null),
        ];
        foreach (var fund in projects)
        {
            var income = gifts[fund.Id].Sum(d => d.Amount)
                + rows[fund.Id].Where(m => string.Equals(m.Direction, FundTypes.Inflow, StringComparison.Ordinal)).Sum(m => m.Amount);
            var released = rows[fund.Id].Where(m => string.Equals(m.Direction, FundTypes.Outflow, StringComparison.Ordinal)).Sum(m => m.Amount);
            var balance = income - released;
            decimal? progress = fund.TargetAmount is { } target and > 0m ? Math.Round(balance / target * 100m, 2, MidpointRounding.ToZero) : null;
            result.Add(new FundBalanceDto(fund.Id, fund.Code, fund.Name, fund.FundType, fund.IsActive, fund.TargetAmount, income, released, balance, progress));
        }

        var restricted = result.Skip(1).Sum(f => f.Balance);
        return new FundBalancesDto(result, new FundBalanceTotalsDto(restricted, free, restricted + free));
    }
}
