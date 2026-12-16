// <copyright file="CreditInsuranceLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Dashboard;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>
/// The figures and rules of the credit insurance (Laravel "InsuranceService"): a cover can only be added to a policy in force, the
/// covers granted under a policy stay within its total cover, and a customer has one live cover (requested or granted) per
/// policy. The insured limit of a customer is the sum of its granted, unexpired covers under policies in force.
/// </summary>
/// <param name="policies">The policies.</param>
/// <param name="covers">The covers.</param>
public sealed class CreditInsuranceLedger(IRepository<CreditInsurancePolicy> policies, IRepository<CreditInsuranceCover> covers)
{
    private const int ExpiryWarningDays = 30;

    /// <summary>Adds up the covers granted under a policy.</summary>
    /// <param name="policyId">The policy.</param>
    /// <param name="exceptCoverId">A cover to leave out, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The granted total.</returns>
    public async Task<decimal> GrantedTotalAsync(Guid policyId, Guid? exceptCoverId, CancellationToken cancellationToken)
    {
        var granted = await covers.ListAsync(c => c.PolicyId == policyId && c.Status == CreditInsuranceCoverStatuses.Granted && c.Id != exceptCoverId, cancellationToken).ConfigureAwait(false);
        return ReceivablesMath.Round(granted.Sum(c => c.InsuredLimit));
    }

    /// <summary>Adds up the covers granted under each of several policies.</summary>
    /// <param name="policyIds">The policies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The granted total by policy; a policy without covers is left out.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> GrantedTotalsAsync(IReadOnlyCollection<Guid> policyIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policyIds);
        return GrantedTotalsCoreAsync(policyIds, cancellationToken);
    }

    /// <summary>Reads the insured limit of customers on a day.</summary>
    /// <param name="customerIds">The customers.</param>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The insured limit by customer; a customer without a cover in force is left out.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> InsuredLimitsAsync(IReadOnlyCollection<Guid> customerIds, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customerIds);
        return InsuredLimitsCoreAsync(customerIds, today, cancellationToken);
    }

    /// <summary>Reads the insurance block of the credit dashboard.</summary>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies in force, what is insured under them and how many end within thirty days.</returns>
    public async Task<CreditDashboardInsuranceDto> DashboardAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var active = (await policies.ListAsync(p => p.Status == CreditInsurancePolicyStatuses.Active, cancellationToken).ConfigureAwait(false))
            .Where(p => p.IsInForceOn(today))
            .ToList();
        var totals = await GrantedTotalsAsync([.. active.Select(p => p.Id)], cancellationToken).ConfigureAwait(false);
        var warning = today.AddDays(ExpiryWarningDays);
        return new CreditDashboardInsuranceDto
        {
            ActivePolicies = active.Count,
            InsuredTotal = ReceivablesMath.Round(totals.Values.Sum()),
            ExpiringWithin30Days = active.Count(p => p.EndsOn <= warning),
        };
    }

    /// <summary>Fails when a cover cannot be recorded under its policy as it is.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="cover">The cover, new or already stored, with the values it is going to have.</param>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the cover is allowed.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The policy is not in force, the cover outlasts it, the customer already has a live cover under it, or the granted covers would go over its total cover.</exception>
    public Task EnsureCoverAllowedAsync(CreditInsurancePolicy policy, CreditInsuranceCover cover, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(cover);
        return EnsureCoverAllowedCoreAsync(policy, cover, today, cancellationToken);
    }

    /// <summary>Fails when the covers granted under a policy are above its total cover.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the total cover is enough.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The granted covers are above the total cover of the policy.</exception>
    public Task EnsureTotalCoverAsync(CreditInsurancePolicy policy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return EnsureTotalCoverCoreAsync(policy, cancellationToken);
    }

    private static string Format(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private async Task<IReadOnlyDictionary<Guid, decimal>> GrantedTotalsCoreAsync(IReadOnlyCollection<Guid> policyIds, CancellationToken cancellationToken)
    {
        if (policyIds.Count == 0)
        {
            return new Dictionary<Guid, decimal>();
        }

        var ids = policyIds.Distinct().ToList();
        var granted = await covers.ListAsync(c => ids.Contains(c.PolicyId) && c.Status == CreditInsuranceCoverStatuses.Granted, cancellationToken).ConfigureAwait(false);
        return granted.GroupBy(c => c.PolicyId).ToDictionary(g => g.Key, g => ReceivablesMath.Round(g.Sum(c => c.InsuredLimit)));
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> InsuredLimitsCoreAsync(IReadOnlyCollection<Guid> customerIds, DateOnly today, CancellationToken cancellationToken)
    {
        if (customerIds.Count == 0)
        {
            return new Dictionary<Guid, decimal>();
        }

        var customers = customerIds.Distinct().ToList();
        var granted = await covers.ListAsync(c => customers.Contains(c.CustomerId) && c.Status == CreditInsuranceCoverStatuses.Granted, cancellationToken).ConfigureAwait(false);
        var alive = granted.Where(c => c.ExpiresOn is null || c.ExpiresOn >= today).ToList();
        var policyIds = alive.Select(c => c.PolicyId).Distinct().ToList();
        var inForce = (await policies.ListAsync(p => policyIds.Contains(p.Id), cancellationToken).ConfigureAwait(false))
            .Where(p => p.IsInForceOn(today))
            .Select(p => p.Id)
            .ToHashSet();
        return alive
            .Where(c => inForce.Contains(c.PolicyId))
            .GroupBy(c => c.CustomerId)
            .ToDictionary(g => g.Key, g => ReceivablesMath.Round(g.Sum(c => c.InsuredLimit)));
    }

    private async Task EnsureCoverAllowedCoreAsync(CreditInsurancePolicy policy, CreditInsuranceCover cover, DateOnly today, CancellationToken cancellationToken)
    {
        var live = CreditInsuranceCoverStatuses.IsLive(cover.Status);
        if (live && !policy.IsInForceOn(today))
        {
            throw CreditManagementErrors.InsurancePolicyNotActive();
        }

        if (live && cover.ExpiresOn is { } expires && expires > policy.EndsOn)
        {
            throw CreditManagementErrors.InsurancePeriod();
        }

        if (live)
        {
            var theirs = await covers.ListAsync(c => c.PolicyId == policy.Id && c.CustomerId == cover.CustomerId && c.Id != cover.Id, cancellationToken).ConfigureAwait(false);
            if (theirs.Any(c => CreditInsuranceCoverStatuses.IsLive(c.Status)))
            {
                throw CreditManagementErrors.InsuranceDuplicate();
            }
        }

        if (string.Equals(cover.Status, CreditInsuranceCoverStatuses.Granted, StringComparison.Ordinal) && policy.MaxTotalCover is { } ceiling)
        {
            var others = await GrantedTotalAsync(policy.Id, cover.Id, cancellationToken).ConfigureAwait(false);
            if (others + cover.InsuredLimit > ceiling)
            {
                throw CreditManagementErrors.InsuranceTotalExceeded("insured_limit", Format(others));
            }
        }
    }

    private async Task EnsureTotalCoverCoreAsync(CreditInsurancePolicy policy, CancellationToken cancellationToken)
    {
        if (policy.MaxTotalCover is not { } ceiling)
        {
            return;
        }

        var granted = await GrantedTotalAsync(policy.Id, exceptCoverId: null, cancellationToken).ConfigureAwait(false);
        if (granted > ceiling)
        {
            throw CreditManagementErrors.InsuranceTotalExceeded("max_total_cover", Format(granted));
        }
    }
}
