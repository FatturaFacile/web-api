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
    /// <summary>The active requirements that apply to a supplier in a country.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="country">The country.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requirements.</returns>
    public async Task<IReadOnlyList<SupplierDocumentRequirement>> RequirementsAsync(Supplier supplier, string country, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        var rows = await requirements.ListAsync(r => r.IsActive && (r.Country == null || r.Country == country), cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(r => r.SupplierCategoryId is null || r.SupplierCategoryId == supplier.SupplierCategoryId).OrderBy(r => r.SortOrder).ThenBy(r => r.Code, StringComparer.Ordinal)];
    }

    /// <summary>The codes of mandatory requirements without a usable document.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="country">The country.</param>
    /// <param name="acceptedOnly">Whether only accepted documents count; otherwise pending ones count too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    public async Task<IReadOnlyList<string>> MissingAsync(Supplier supplier, string country, bool acceptedOnly, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        var applicable = await RequirementsAsync(supplier, country, cancellationToken).ConfigureAwait(false);
        var documents = await submissions.ListAsync(s => s.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        return [.. applicable
            .Where(r => r.IsMandatory && !documents.Any(d => d.RequirementId == r.Id
                && (d.Status == SupplierPortalVocabulary.Accepted || (!acceptedOnly && d.Status == SupplierPortalVocabulary.Pending))
                && (d.ExpiresAt is not { } expiry || expiry >= today)))
            .Select(r => r.Code)];
    }

    /// <summary>Presents an onboarding.</summary>
    /// <param name="onboarding">The onboarding.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<SupplierPortalOnboardingDto> PresentAsync(SupplierPortalOnboarding onboarding, Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(onboarding);
        ArgumentNullException.ThrowIfNull(supplier);
        var missing = await MissingAsync(supplier, onboarding.Country, acceptedOnly: true, cancellationToken).ConfigureAwait(false);
        return new SupplierPortalOnboardingDto(onboarding.Id, supplier.Id, supplier.CompanyName, onboarding.Status, onboarding.Country, onboarding.InvitationEmail, onboarding.InvitedAt, onboarding.ReviewStartedAt, onboarding.DecidedAt, onboarding.DecisionNotes, onboarding.StatusReason, missing);
    }

    /// <summary>Presents a requirement.</summary>
    /// <param name="r">The requirement.</param>
    /// <returns>The view.</returns>
    public static DocumentRequirementDto ToDto(SupplierDocumentRequirement r)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new DocumentRequirementDto(r.Id, r.Code, r.Name, r.Country, r.IsMandatory, r.RequiresExpiry, r.ValidityDays, r.AlertDays, r.IsActive, r.SortOrder, r.Criticality, r.SupplierCategoryId, r.LegalReference, r.IssuingAuthority);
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
}
