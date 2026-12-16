// <copyright file="InsurancePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Builds the answers of the insurance policies, with what is granted under them, and of the covers, with their customer.</summary>
/// <param name="ledger">The insurance figures.</param>
/// <param name="source">The customer reader.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InsurancePresenter(CreditInsuranceLedger ledger, CustomerScoringSource source, ITenantCalendar calendar, IMapper mapper)
{
    /// <summary>Builds the answers of policies.</summary>
    /// <param name="items">The policies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies in the same order.</returns>
    public Task<IReadOnlyList<InsurancePolicyDto>> PoliciesAsync(IReadOnlyCollection<CreditInsurancePolicy> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return PoliciesCoreAsync(items, cancellationToken);
    }

    /// <summary>Builds the answer of a policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy with what is granted under it.</returns>
    public async Task<InsurancePolicyDto> PolicyAsync(CreditInsurancePolicy policy, CancellationToken cancellationToken) =>
        (await PoliciesAsync([policy], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Builds the answers of covers.</summary>
    /// <param name="items">The covers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The covers in the same order, with the name of their customer.</returns>
    public Task<IReadOnlyList<InsuranceCoverDto>> CoversAsync(IReadOnlyCollection<CreditInsuranceCover> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return CoversCoreAsync(items, cancellationToken);
    }

    /// <summary>Builds the answer of a cover.</summary>
    /// <param name="cover">The cover.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cover with the name of its customer.</returns>
    public async Task<InsuranceCoverDto> CoverAsync(CreditInsuranceCover cover, CancellationToken cancellationToken) =>
        (await CoversAsync([cover], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<InsurancePolicyDto>> PoliciesCoreAsync(IReadOnlyCollection<CreditInsurancePolicy> items, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var totals = await ledger.GrantedTotalsAsync([.. items.Select(p => p.Id)], cancellationToken).ConfigureAwait(false);
        return [.. items.Select(p => mapper.Map<InsurancePolicyDto>(p) with { GrantedTotal = totals.GetValueOrDefault(p.Id), IsInForce = p.IsInForceOn(today) })];
    }

    private async Task<IReadOnlyList<InsuranceCoverDto>> CoversCoreAsync(IReadOnlyCollection<CreditInsuranceCover> items, CancellationToken cancellationToken)
    {
        var names = await source.NamesAsync([.. items.Select(c => c.CustomerId)], cancellationToken).ConfigureAwait(false);
        return [.. items.Select(c => mapper.Map<InsuranceCoverDto>(c) with { CustomerName = names.GetValueOrDefault(c.CustomerId) })];
    }
}
