// <copyright file="SupplierComplianceEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>
/// Decides whether a supplier passes a stage (Laravel "SupplierEligibilityService"): qualification status, mandatory
/// certificates and vendor rating against the company policy and the active overrides.
/// </summary>
/// <param name="policy">The policy.</param>
/// <param name="vault">The certificate vault.</param>
/// <param name="overrides">The overrides.</param>
public sealed class SupplierComplianceEvaluator(SupplierRatingPolicy policy, SupplierVault vault, IRepository<SupplierPoOverride> overrides)
{
    /// <summary>Evaluates a stage.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="stage">The stage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public Task<PoEligibilityDto> EvaluateAsync(Supplier supplier, string stage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return EvaluateCoreAsync(supplier, stage, cancellationToken);
    }

    private async Task<SupplierPoOverride?> ActiveOverrideAsync(Guid supplierId, string stage, CancellationToken cancellationToken)
    {
        var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await overrides.ListAsync(o => o.SupplierId == supplierId && o.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        return rows
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefault(o => (o.ValidUntil is null || o.ValidUntil >= today) && o.Actions.Split(',').Contains(stage, StringComparer.Ordinal));
    }

    private async Task<PoEligibilityDto> EvaluateCoreAsync(Supplier supplier, string stage, CancellationToken cancellationToken)
    {
        var settings = await policy.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var mode = SupplierRatingPolicy.ModeFor(settings, stage);
        var severity = string.Equals(mode, "warn", StringComparison.Ordinal) ? "warn" : "block";
        var issues = new List<ComplianceIssue>();
        var status = supplier.QualificationStatus;
        var blacklisted = string.Equals(status, SupplierQualificationStatuses.Blacklisted, StringComparison.Ordinal);
        var stopped = blacklisted || string.Equals(status, SupplierQualificationStatuses.Suspended, StringComparison.Ordinal);
        if (settings.BlockOnStatus && stopped)
        {
            var code = blacklisted ? "supplier_blacklisted" : "supplier_suspended";
            issues.Add(new ComplianceIssue(code, Severity: severity));
        }

        if (settings.BlockOnCertifications)
        {
            var state = await vault.ReadAsync(supplier, cancellationToken).ConfigureAwait(false);
            issues.AddRange(state.BlockingIssues.Select(i => i with { Severity = severity }));
        }

        var score = supplier.RatingScore;
        if (settings.BlockOnRating && score < settings.MinimumScore)
        {
            issues.Add(new ComplianceIssue("rating_below_minimum", Severity: severity));
        }

        var active = issues.Count == 0 ? null : await ActiveOverrideAsync(supplier.Id, stage, cancellationToken).ConfigureAwait(false);
        var eligible = issues.Count == 0 || !string.Equals(mode, "block", StringComparison.Ordinal) || active is not null;
        return new PoEligibilityDto(
            supplier.Id,
            stage,
            mode,
            eligible,
            string.Equals(mode, "off", StringComparison.Ordinal) ? [] : issues,
            active is null ? null : new EligibilityOverride(active.Id, active.Reason, active.ValidUntil),
            new EligibilityRating(score, score is null ? null : supplier.Rating));
    }
}
