// <copyright file="SupplierDossierBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Computes which documents a supplier owes, which it has and which of them block.</summary>
/// <param name="onboardings">The onboardings.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="submissions">The documents.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="reader">The onboarding reader.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierDossierBuilder(
    IRepository<SupplierPortalOnboarding> onboardings,
    IRepository<Contact> contacts,
    IRepository<SupplierDocumentSubmission> submissions,
    IRepository<SupplierComplianceOverride> overrides,
    SupplierOnboardingReader reader,
    TimeProvider clock)
{
    private const string Approved = "APPROVED";
    private const string Missing = "MISSING";

    /// <summary>Gets an override as the API shows it.</summary>
    /// <param name="value">The override.</param>
    /// <param name="now">The moment.</param>
    /// <returns>The data.</returns>
    public static ComplianceOverrideDto ToDto(SupplierComplianceOverride value, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ComplianceOverrideDto(value.Id, value.SupplierId, value.Scope, value.Reason, value.GrantedBy, value.GrantedAt, value.ExpiresAt, value.RevokedAt, value.RevokedBy, value.RevokeReason, value.RevokedAt is null && value.ExpiresAt > now, value.UseCount, value.LastUsedAt);
    }

    /// <summary>Gets the country whose requirements apply to a supplier.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the country: of the onboarding, else of the contact, else Italy.</returns>
    public Task<string> CountryOfAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return CountryOfCoreAsync(supplier, cancellationToken);
    }

    /// <summary>Builds the dossier of a supplier.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the dossier.</returns>
    public Task<SupplierDossier> BuildAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return BuildCoreAsync(supplier, cancellationToken);
    }

    private async Task<string> CountryOfCoreAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var opened = await onboardings.ListAsync(o => o.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        if (opened.Count > 0)
        {
            return opened[0].Country.ToUpperInvariant();
        }

        var contact = await contacts.GetByIdAsync(supplier.ContactId ?? supplier.Id, cancellationToken).ConfigureAwait(false);
        return string.IsNullOrWhiteSpace(contact?.Country) ? "IT" : contact.Country.ToUpperInvariant();
    }

    private async Task<SupplierDossier> BuildCoreAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var country = await CountryOfAsync(supplier, cancellationToken).ConfigureAwait(false);
        var applicable = await reader.RequirementsAsync(supplier, country, cancellationToken).ConfigureAwait(false);
        var documents = await submissions.ListAsync(s => s.SupplierId == supplier.Id && s.Status != SupplierPortalVocabulary.Superseded, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        var granted = await overrides.ListAsync(o => o.SupplierId == supplier.Id && o.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        List<ComplianceOverrideDto> active = [.. granted.Where(o => o.ExpiresAt > now).OrderBy(o => o.ExpiresAt).Select(o => ToDto(o, now))];
        var covering = active.Count > 0 ? active[0] : null;
        List<DossierRowDto> rows =
        [
            .. applicable.Select(r => Row(r, [.. documents.Where(d => d.RequirementId == r.Id).OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id)], covering)),
        ];
        List<BlockingIssueDto> issues = [.. rows.Where(r => r.IsBlocking).Select(r => new BlockingIssueDto(r.Requirement.Id, r.Requirement.Code, r.Reason!))];
        var required = rows.Where(r => r.Requirement.IsMandatory || string.Equals(r.Requirement.Criticality, SupplierDocumentCatalogue.Blocking, StringComparison.Ordinal)).ToList();
        var approved = required.Count(r => string.Equals(r.Status, Approved, StringComparison.Ordinal));
        var percent = required.Count == 0 ? null : Math.Round(approved * 100m / required.Count, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);
        var warnings = rows.Count(r => r.Reason is not null && !string.Equals(r.Requirement.Criticality, SupplierDocumentCatalogue.Blocking, StringComparison.Ordinal));
        var summary = new ComplianceSummaryDto(issues.Count > 0, issues, percent, required.Count, approved, warnings);
        return new SupplierDossier(country, summary, active, rows);
    }

    private DossierRowDto Row(SupplierDocumentRequirement requirement, List<SupplierDocumentSubmission> versions, ComplianceOverrideDto? covering)
    {
        var shown = versions.ConvertAll(d => reader.ToDto(d, requirement) with { ReviewerNotes = d.ReviewerNotes, Criticality = SupplierDocumentCatalogue.Level(requirement.Criticality) });
        var valid = shown.Find(d => string.Equals(d.VerificationStatus, Approved, StringComparison.Ordinal));
        var latest = shown.Count > 0 ? shown[0] : null;
        var current = valid ?? latest;
        var pending = valid is not null && latest is not null && string.Equals(latest.Status, SupplierPortalVocabulary.Submitted, StringComparison.Ordinal) ? latest : null;
        var status = current?.VerificationStatus ?? Missing;
        var reason = status switch
        {
            Approved => null,
            "REJECTED" => "rejected",
            "EXPIRED" => "expired",
            _ => shown.Exists(d => string.Equals(d.VerificationStatus, "EXPIRED", StringComparison.Ordinal)) ? "expired" : "missing",
        };
        var blocking = reason is not null && SupplierDocumentCatalogue.IsBlocking(requirement.Criticality);
        var line = new DossierRequirementDto(
            requirement.Id,
            requirement.Code,
            requirement.Name,
            SupplierDocumentCatalogue.TextKey(requirement.Code, "NAME"),
            SupplierDocumentCatalogue.TextKey(requirement.Code, "DESCRIPTION"),
            requirement.Country,
            SupplierDocumentCatalogue.Level(requirement.Criticality),
            requirement.IsMandatory,
            requirement.RequiresExpiry,
            requirement.LegalReference,
            requirement.IssuingAuthority,
            SupplierDocumentCatalogue.AlertSteps(requirement.Code, requirement.AlertDays));
        return new DossierRowDto(line, status, reason, blocking, current?.DaysToExpiry, blocking ? covering : null, current, pending);
    }
}
