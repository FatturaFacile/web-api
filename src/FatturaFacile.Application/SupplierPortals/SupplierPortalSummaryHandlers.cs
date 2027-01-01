// <copyright file="SupplierPortalSummaryHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The figures of the supplier portal dashboard.</summary>
/// <param name="onboardings">The onboardings.</param>
/// <param name="documents">The documents.</param>
/// <param name="bankChanges">The bank detail changes.</param>
/// <param name="profiles">The risk flags.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierPortalSummaryHandlers(
    IRepository<SupplierPortalOnboarding> onboardings,
    IRepository<SupplierDocumentSubmission> documents,
    IRepository<SupplierBankChange> bankChanges,
    IRepository<SupplierRiskProfile> profiles,
    TimeProvider clock)
    : IRequestHandler<GetSupplierPortalSummaryQuery, SupplierPortalSummaryDto>
{
    private static readonly string[] Statuses =
    [
        SupplierPortalVocabulary.Invited,
        SupplierPortalVocabulary.RegistrationSubmitted,
        SupplierPortalVocabulary.DocumentsRequired,
        SupplierPortalVocabulary.UnderReview,
        SupplierPortalVocabulary.Approved,
        SupplierPortalVocabulary.Rejected,
        SupplierPortalVocabulary.Blocked,
    ];

    /// <inheritdoc/>
    public Task<SupplierPortalSummaryDto> Handle(GetSupplierPortalSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SummariseAsync(cancellationToken);
    }

    private async Task<SupplierPortalSummaryDto> SummariseAsync(CancellationToken cancellationToken)
    {
        var rows = await onboardings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var risks = await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var horizon = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime).AddDays(30);
        var toReview = await documents.CountAsync(d => d.Status == SupplierPortalVocabulary.Submitted, cancellationToken).ConfigureAwait(false);
        var expiring = await documents.CountAsync(d => d.Status == SupplierPortalVocabulary.Accepted && d.ExpiresAt != null && d.ExpiresAt <= horizon, cancellationToken).ConfigureAwait(false);
        var open = await bankChanges.CountAsync(c => c.Status == SupplierPortalVocabulary.Pending, cancellationToken).ConfigureAwait(false);
        return new SupplierPortalSummaryDto(
            Statuses.ToDictionary(s => s, s => rows.Count(r => string.Equals(r.Status, s, StringComparison.Ordinal)), StringComparer.Ordinal),
            toReview,
            expiring,
            open,
            SupplierPortalVocabulary.RiskLevels.ToDictionary(l => l, l => risks.Count(r => string.Equals(r.Level, l, StringComparison.Ordinal)), StringComparer.Ordinal));
    }
}
