// <copyright file="PrintTemplateWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Persists a validated template: the row, its protected zones, the switch of the default template of a document type and the immutable version
/// snapshot of every save. Everything is written in the transaction of the request.
/// </summary>
/// <param name="templates">The templates.</param>
/// <param name="versions">The versions.</param>
/// <param name="zones">The protected zones.</param>
/// <param name="letterheads">The letterhead profiles.</param>
/// <param name="tenantProvider">The company of the request.</param>
public sealed class PrintTemplateWriter(
    IRepository<PrintDocumentTemplate> templates,
    IRepository<PrintDocumentTemplateVersion> versions,
    IRepository<ProtectedRegulatoryZone> zones,
    IRepository<TenantLetterheadProfile> letterheads,
    ITenantProvider tenantProvider)
{
    private const int MaxSummary = 255;

    /// <summary>Creates a template (version 1) or applies the draft to an existing one (next version).</summary>
    /// <param name="existing">The template to change, or <see langword="null"/> to create one.</param>
    /// <param name="draft">The draft.</param>
    /// <param name="summary">What changed; the summary of the draft when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template with its zones and versions.</returns>
    public Task<PrintTemplateState> PersistAsync(PrintDocumentTemplate? existing, PrintTemplateDraft draft, string? summary, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return PersistCoreAsync(existing, draft, summary, cancellationToken);
    }

    /// <summary>Makes a template the default of its document type: only one template per company and document type is the default.</summary>
    /// <param name="template">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the other defaults are cleared.</returns>
    public Task MakeDefaultAsync(PrintDocumentTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return MakeDefaultCoreAsync(template, cancellationToken);
    }

    private static string? Truncate(string? summary) => summary is { Length: > MaxSummary } ? summary[..MaxSummary] : summary;

    private async Task<PrintTemplateState> PersistCoreAsync(PrintDocumentTemplate? existing, PrintTemplateDraft draft, string? summary, CancellationToken cancellationToken)
    {
        if (draft.LetterheadProfileId is { } profile && !await letterheads.AnyAsync(l => l.Id == profile, cancellationToken).ConfigureAwait(false))
        {
            throw PrintDesignerErrors.LetterheadNotFound();
        }

        var template = existing ?? new PrintDocumentTemplate { VersionNumber = 0 };
        template.LetterheadProfileId = draft.LetterheadProfileId;
        template.Name = draft.Name;
        template.Description = draft.Description;
        template.DocumentType = draft.DocumentType;
        template.PageSize = draft.PageSize;
        template.CustomWidthMm = draft.CustomWidthMm;
        template.CustomHeightMm = draft.CustomHeightMm;
        template.Orientation = draft.Orientation;
        template.LayoutSchemaJson = draft.Layout.GetRawText();
        template.CssPrintStyles = draft.Css;
        template.IsActive = draft.IsActive;
        template.VersionNumber++;
        var previousVersions = await SaveRowAsync(template, existing is null, cancellationToken).ConfigureAwait(false);
        var savedZones = await SyncZonesAsync(template, draft, cancellationToken).ConfigureAwait(false);
        if (draft.IsDefault)
        {
            await MakeDefaultAsync(template, cancellationToken).ConfigureAwait(false);
        }

        var snapshot = new PrintDocumentTemplateVersion
        {
            TemplateId = template.Id,
            VersionNumber = template.VersionNumber,
            LayoutSchemaJson = template.LayoutSchemaJson,
            CssPrintStyles = template.CssPrintStyles,
            ProtectedZonesSnapshotJson = PrintTemplateJson.WriteZones(savedZones),
            GeometrySnapshotJson = PrintTemplateJson.WriteGeometry(template),
            ChangeSummary = Truncate(summary ?? draft.ChangeSummary),
        };
        await versions.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        return new PrintTemplateState(template, savedZones, [snapshot, .. previousVersions]);
    }

    private async Task MakeDefaultCoreAsync(PrintDocumentTemplate template, CancellationToken cancellationToken)
    {
        var id = template.Id;
        var type = template.DocumentType;

        // System templates (no company) are never written: only the defaults of the company are cleared.
        var others = await templates.ListAsync(t => t.DocumentType == type && t.Id != id && t.IsDefaultForTenant && t.TenantId != null, cancellationToken).ConfigureAwait(false);
        foreach (var other in others)
        {
            other.IsDefaultForTenant = false;
            templates.Update(other);
        }

        template.IsDefaultForTenant = true;
    }

    private async Task<IReadOnlyList<PrintDocumentTemplateVersion>> SaveRowAsync(PrintDocumentTemplate template, bool isNew, CancellationToken cancellationToken)
    {
        if (isNew)
        {
            template.IsDefaultForTenant = false;
            template.IsSystem = false;

            // The response is built before the row is saved, and a template without a company reads as a system one
            template.AssignTenant(tenantProvider.TenantId);
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
            return [];
        }

        templates.Update(template);
        var id = template.Id;
        return await versions.ListAsync(v => v.TemplateId == id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<ProtectedRegulatoryZone>> SyncZonesAsync(PrintDocumentTemplate template, PrintTemplateDraft draft, CancellationToken cancellationToken)
    {
        var id = template.Id;
        var current = template.VersionNumber == 1
            ? []
            : await zones.ListAsync(z => z.TemplateId == id, cancellationToken).ConfigureAwait(false);
        var kept = new List<ProtectedRegulatoryZone>();
        foreach (var spec in draft.Zones)
        {
            var zone = current.FirstOrDefault(z => string.Equals(z.ZoneType, spec.Type, StringComparison.Ordinal));
            var isNew = zone is null;
            zone ??= new ProtectedRegulatoryZone { TemplateId = id, ZoneType = spec.Type };
            zone.LockedDimensionsMm = PrintZoneTypes.LockedDimensionsJson(spec.Type);
            zone.EnforcedFontFamily = spec.EnforcedFont;
            zone.PerforationScissorsLineEnabled = spec.PerforationScissorsLine;
            zone.IsLocked = spec.Locked;
            if (isNew)
            {
                await zones.AddAsync(zone, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                zones.Update(zone);
            }

            kept.Add(zone);
        }

        foreach (var removed in current.Where(zone => !kept.Contains(zone)))
        {
            zones.Remove(removed);
        }

        return kept;
    }
}
