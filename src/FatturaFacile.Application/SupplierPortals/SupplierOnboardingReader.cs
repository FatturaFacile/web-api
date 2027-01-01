// <copyright file="SupplierOnboardingReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Reads requirements and documents of a supplier and presents onboardings.</summary>
/// <param name="requirements">The requirements.</param>
/// <param name="submissions">The documents.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierOnboardingReader(
    IRepository<SupplierDocumentRequirement> requirements,
    IRepository<SupplierDocumentSubmission> submissions,
    TimeProvider clock)
{
    /// <summary>Presents a requirement.</summary>
    /// <param name="r">The requirement.</param>
    /// <returns>The view.</returns>
    public static DocumentRequirementDto ToRequirementDto(SupplierDocumentRequirement r)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new DocumentRequirementDto(r.Id, r.Code, r.Name, r.Country, r.IsMandatory, r.RequiresExpiry, r.ValidityDays, r.AlertDays, r.IsActive, r.SortOrder, r.Criticality, r.SupplierCategoryId, r.LegalReference, r.IssuingAuthority);
    }

    /// <summary>The active requirements that apply to a supplier in a country.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="country">The country.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requirements.</returns>
    public Task<IReadOnlyList<SupplierDocumentRequirement>> RequirementsAsync(Supplier supplier, string country, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return RequirementsCoreAsync(supplier, country, cancellationToken);
    }

    /// <summary>The codes of mandatory requirements without a usable document.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="country">The country.</param>
    /// <param name="acceptedOnly">Whether only accepted documents count; otherwise pending ones count too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    public Task<IReadOnlyList<string>> MissingAsync(Supplier supplier, string country, bool acceptedOnly, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return MissingCoreAsync(supplier, country, acceptedOnly, cancellationToken);
    }

    /// <summary>Presents an onboarding.</summary>
    /// <param name="onboarding">The onboarding.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<SupplierPortalOnboardingDto> PresentAsync(SupplierPortalOnboarding onboarding, Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(onboarding);
        ArgumentNullException.ThrowIfNull(supplier);
        return PresentCoreAsync(onboarding, supplier, cancellationToken);
    }

    /// <summary>Presents a document.</summary>
    /// <param name="s">The document.</param>
    /// <param name="requirement">Its requirement.</param>
    /// <returns>The view.</returns>
    public DocumentSubmissionDto ToDto(SupplierDocumentSubmission s, SupplierDocumentRequirement? requirement)
    {
        ArgumentNullException.ThrowIfNull(s);
        var expired = s.ExpiresAt is { } expiry && expiry < DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        return new DocumentSubmissionDto(s.Id, s.SupplierId, s.RequirementId, requirement?.Code, requirement?.Name, s.Status, s.Reference, s.IssuedAt, s.ExpiresAt, expired, s.FilePath is not null, s.OriginalName, s.MimeType, s.FileSize, s.SubmittedVia, s.ReviewedAt, s.RejectionReason, s.CreatedAt);
    }

    private static bool Covers(SupplierDocumentSubmission document, bool acceptedOnly, DateOnly today)
    {
        var counts = string.Equals(document.Status, SupplierPortalVocabulary.Accepted, StringComparison.Ordinal)
            || (!acceptedOnly && string.Equals(document.Status, SupplierPortalVocabulary.Pending, StringComparison.Ordinal));
        return counts && (document.ExpiresAt is not { } expiry || expiry >= today);
    }

    private async Task<IReadOnlyList<SupplierDocumentRequirement>> RequirementsCoreAsync(Supplier supplier, string country, CancellationToken cancellationToken)
    {
        var rows = await requirements.ListAsync(r => r.IsActive && (r.Country == null || r.Country == country), cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(r => r.SupplierCategoryId is null || r.SupplierCategoryId == supplier.SupplierCategoryId).OrderBy(r => r.SortOrder).ThenBy(r => r.Code, StringComparer.Ordinal)];
    }

    private async Task<IReadOnlyList<string>> MissingCoreAsync(Supplier supplier, string country, bool acceptedOnly, CancellationToken cancellationToken)
    {
        var applicable = await RequirementsAsync(supplier, country, cancellationToken).ConfigureAwait(false);
        var documents = await submissions.ListAsync(s => s.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var missing = applicable
            .Where(r => r.IsMandatory && !documents.Any(d => d.RequirementId == r.Id && Covers(d, acceptedOnly, today)))
            .Select(r => r.Code);
        return [.. missing];
    }

    private async Task<SupplierPortalOnboardingDto> PresentCoreAsync(SupplierPortalOnboarding onboarding, Supplier supplier, CancellationToken cancellationToken)
    {
        var missing = await MissingAsync(supplier, onboarding.Country, acceptedOnly: true, cancellationToken).ConfigureAwait(false);
        return new SupplierPortalOnboardingDto(onboarding.Id, supplier.Id, supplier.CompanyName, onboarding.Status, onboarding.Country, onboarding.InvitationEmail, onboarding.InvitedAt, onboarding.ReviewStartedAt, onboarding.DecidedAt, onboarding.DecisionNotes, onboarding.StatusReason, missing);
    }
}
