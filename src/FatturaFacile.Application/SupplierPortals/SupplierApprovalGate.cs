// <copyright file="SupplierApprovalGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// What keeps a supplier from being approved: mandatory documents, a passed qualification, no failed check and no
/// critical risk.
/// </summary>
/// <param name="reader">The document reader.</param>
/// <param name="qualification">The qualification tables.</param>
/// <param name="risk">The risk evaluator.</param>
public sealed class SupplierApprovalGate(
    SupplierOnboardingReader reader,
    SupplierQualificationStore qualification,
    SupplierRiskEvaluator risk)
{
    /// <summary>The blocker of a mandatory document that is not accepted.</summary>
    public const string DocumentBlocker = "document_not_accepted";

    /// <summary>Assesses a supplier; the caller decides whether the recalculated risk flag is saved.</summary>
    /// <param name="onboarding">The onboarding.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The blockers, the newest completed assessment and the risk flag.</returns>
    public Task<SupplierApprovalReadiness> AssessAsync(SupplierPortalOnboarding onboarding, Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(onboarding);
        ArgumentNullException.ThrowIfNull(supplier);
        return AssessCoreAsync(onboarding, supplier, cancellationToken);
    }

    private async Task<SupplierApprovalReadiness> AssessCoreAsync(SupplierPortalOnboarding onboarding, Supplier supplier, CancellationToken cancellationToken)
    {
        var missing = await reader.MissingAsync(supplier, onboarding.Country, acceptedOnly: true, cancellationToken).ConfigureAwait(false);
        var blockers = missing.Select(code => new SupplierOnboardingBlockerDto(DocumentBlocker, code)).ToList();

        var assessment = await qualification.LatestCompletedAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        if (assessment is null)
        {
            blockers.Add(new SupplierOnboardingBlockerDto("qualification_missing", Detail: null));
        }
        else if (string.Equals(assessment.Outcome, SupplierPortalVocabulary.NotQualified, StringComparison.Ordinal))
        {
            blockers.Add(new SupplierOnboardingBlockerDto("qualification_not_passed", SupplierQualificationScoring.Text(assessment.TotalScore ?? 0m)));
        }

        var checks = await risk.LatestChecksAsync(supplier.Id, pending: null, cancellationToken).ConfigureAwait(false);
        blockers.AddRange(checks
            .Where(c => string.Equals(c.Result, SupplierPortalVocabulary.Failed, StringComparison.Ordinal))
            .Select(c => new SupplierOnboardingBlockerDto("check_failed", c.CheckType)));

        var profile = await risk.EvaluateAsync(supplier, pending: null, cancellationToken).ConfigureAwait(false);
        if (string.Equals(profile.Level, "critical", StringComparison.Ordinal))
        {
            blockers.Add(new SupplierOnboardingBlockerDto("risk_critical", Detail: null));
        }

        return new SupplierApprovalReadiness(blockers, assessment, profile);
    }
}
