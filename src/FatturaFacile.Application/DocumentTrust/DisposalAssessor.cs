// <copyright file="DisposalAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Decides which closed packages can be disposed of: the retention must be over, no legal hold may be in force and no other
/// disposal may be proposed or approved for the package.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="holds">The legal holds.</param>
/// <param name="proposals">The disposal proposals.</param>
/// <param name="clock">The clock.</param>
public sealed class DisposalAssessor(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationPackageHold> holds,
    IRepository<PreservationDisposalProposal> proposals,
    IDateTimeProvider clock)
{
    /// <summary>Assesses every closed package that has a retention date, the first to expire first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessments.</returns>
    public Task<IReadOnlyList<DisposalAssessment>> CandidatesAsync(CancellationToken cancellationToken) => CandidatesCoreAsync(cancellationToken);

    /// <summary>Requires a package that can be disposed of now.</summary>
    /// <param name="package">The package.</param>
    /// <param name="ignoredProposalId">A proposal that does not count as open, such as the one being executed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The package cannot be disposed of.</exception>
    public Task<DisposalAssessment> RequireEligibleAsync(PreservationPackage package, Guid? ignoredProposalId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        return RequireEligibleCoreAsync(package, ignoredProposalId, cancellationToken);
    }

    private static DisposalAssessment Assess(PreservationPackage package, DateOnly today, HashSet<Guid> held, HashSet<Guid> open)
    {
        var expiry = package.RetentionUntil!.Value;
        string? reason = null;
        if (held.Contains(package.Id))
        {
            reason = DisposalBlocks.LegalHold;
        }
        else if (open.Contains(package.Id))
        {
            reason = DisposalBlocks.ProposalOpen;
        }
        else if (expiry > today)
        {
            reason = DisposalBlocks.RetentionRunning;
        }

        return new DisposalAssessment(package, expiry, reason);
    }

    private async Task<IReadOnlyList<DisposalAssessment>> CandidatesCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await packages.ListAsync(p => p.Status == PreservationPackageStatuses.Closed && p.RetentionUntil != null, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return [];
        }

        var (held, open) = await LoadBlocksAsync(ignoredProposalId: null, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        return [.. rows.OrderBy(p => p.RetentionUntil).ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ThenBy(p => p.Id).Select(p => Assess(p, today, held, open))];
    }

    private async Task<DisposalAssessment> RequireEligibleCoreAsync(PreservationPackage package, Guid? ignoredProposalId, CancellationToken cancellationToken)
    {
        if (!string.Equals(package.Status, PreservationPackageStatuses.Closed, StringComparison.Ordinal) || package.RetentionUntil is null)
        {
            throw TrustErrors.NotEligible(DisposalBlocks.NotClosed);
        }

        var (held, open) = await LoadBlocksAsync(ignoredProposalId, cancellationToken).ConfigureAwait(false);
        var assessment = Assess(package, DateOnly.FromDateTime(clock.UtcNow), held, open);
        return assessment.BlockedReason is { } reason ? throw TrustErrors.NotEligible(reason) : assessment;
    }

    private async Task<(HashSet<Guid> Held, HashSet<Guid> Open)> LoadBlocksAsync(Guid? ignoredProposalId, CancellationToken cancellationToken)
    {
        var held = (await holds.ListAsync(h => h.ReleasedAt == null, cancellationToken).ConfigureAwait(false)).Select(h => h.PackageId).ToHashSet();
        var open = (await proposals.ListAsync(p => p.Status == PreservationProposalStatuses.Pending || p.Status == PreservationProposalStatuses.Approved, cancellationToken).ConfigureAwait(false))
            .Where(p => p.Id != ignoredProposalId)
            .Select(p => p.PackageId)
            .ToHashSet();
        return (held, open);
    }
}
