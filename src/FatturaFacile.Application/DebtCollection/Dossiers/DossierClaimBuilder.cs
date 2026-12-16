// <copyright file="DossierClaimBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Proposals;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Prices the invoices of an enforcement request: the open amount, the default interest of the Swiss policy up to the day of the dossier and the payments and credits received.</summary>
/// <param name="policies">The policy resolver.</param>
/// <param name="rates">The interest rate resolver.</param>
/// <param name="settlements">The settlements of the open items.</param>
public sealed class DossierClaimBuilder(PolicyResolver policies, InterestRateResolver rates, IRepository<ReceivableSettlement> settlements)
{
    /// <summary>Builds the claims.</summary>
    /// <param name="selection">The customer and its overdue items.</param>
    /// <param name="asOf">The day the interest is calculated to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy that applies and the claims, one per item.</returns>
    public Task<(ResolvedPolicy Policy, IReadOnlyList<DossierClaim> Claims)> BuildAsync(OverdueSelection selection, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selection);
        return BuildCoreAsync(selection, asOf, cancellationToken);
    }

    private async Task<(ResolvedPolicy Policy, IReadOnlyList<DossierClaim> Claims)> BuildCoreAsync(OverdueSelection selection, DateOnly asOf, CancellationToken cancellationToken)
    {
        var policy = await policies.ResolveAsync(DebtJurisdictions.Switzerland, selection.Currency, selection.Customer.Id, cancellationToken).ConfigureAwait(false)
            ?? throw DebtCollectionErrors.NoPolicy();
        var periods = await rates.PeriodsAsync(DebtJurisdictions.Switzerland, cancellationToken).ConfigureAwait(false);
        var itemIds = selection.Items.Select(i => i.Id).ToList();
        var received = (await settlements.ListAsync(s => itemIds.Contains(s.ReceivableItemId) && s.ReversedAt == null, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.ValueDate)
            .ToLookup(s => s.ReceivableItemId);
        var claims = new List<DossierClaim>();
        foreach (var item in selection.Items)
        {
            var priced = ProposalBuilder.PriceInterest(item.OpenAmount, item.DueDate, asOf, policy.Policy, periods, alreadyPosted: 0m);
            claims.Add(new DossierClaim(
                item.Id,
                item.InvoiceId,
                item.DocumentNumber ?? string.Empty,
                item.IssueDate,
                item.DueDate,
                InterestCalculator.Round2(item.OpenAmount),
                InterestCalculator.Round2(item.OriginalAmount),
                priced.Interest,
                priced.Days,
                priced.RatePercent,
                [.. received[item.Id].Select(s => new DossierSettlement(s.SourceType, s.SourceReference, InterestCalculator.Round2(s.Amount), s.ValueDate))]));
        }

        return (policy, claims);
    }
}
