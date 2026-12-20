// <copyright file="PrintSystemTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the system templates of the print designer (<see cref="PrintSystemTemplateCatalog"/>) as global, read-only rows with their protected zones
/// and the snapshot of version 1. Running it again leaves a template that is up to date alone; when the layout of the catalog changed, the template
/// is updated and a new version is recorded. The names are the keys of the translated names.
/// </summary>
/// <param name="context">The context.</param>
public sealed class PrintSystemTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 86;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        foreach (var definition in PrintSystemTemplateCatalog.All)
        {
            var template = await context.Set<PrintDocumentTemplate>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.TenantId == null && t.SystemKey == definition.Key && t.DeletedAt == null, cancellationToken)
                .ConfigureAwait(false);
            var isNew = template is null;
            template ??= new PrintDocumentTemplate { Name = definition.Key, SystemKey = definition.Key, IsSystem = true, VersionNumber = 0 };
            if (isNew)
            {
                _ = context.Set<PrintDocumentTemplate>().Add(template);
            }
            else if (IsCurrent(template, definition))
            {
                continue;
            }

            Apply(template, definition);
            var zones = await SyncZonesAsync(template, definition, cancellationToken).ConfigureAwait(false);
            _ = context.Set<PrintDocumentTemplateVersion>().Add(new PrintDocumentTemplateVersion
            {
                TemplateId = template.Id,
                VersionNumber = template.VersionNumber,
                LayoutSchemaJson = template.LayoutSchemaJson,
                CssPrintStyles = template.CssPrintStyles,
                ProtectedZonesSnapshotJson = PrintTemplateJson.WriteZones(zones),
                GeometrySnapshotJson = PrintTemplateJson.WriteGeometry(template),
                ChangeSummary = isNew ? "System template" : "System template updated",
            });
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static bool IsCurrent(PrintDocumentTemplate template, PrintSystemTemplateDefinition definition) =>
        string.Equals(template.LayoutSchemaJson, definition.LayoutSchemaJson, StringComparison.Ordinal)
        && string.Equals(template.DocumentType, definition.DocumentType, StringComparison.Ordinal)
        && HasSheet(template, definition);

    private static bool HasSheet(PrintDocumentTemplate template, PrintSystemTemplateDefinition definition) =>
        string.Equals(template.PageSize, definition.PageSize, StringComparison.Ordinal)
        && template.CustomWidthMm == definition.CustomWidthMm
        && template.CustomHeightMm == definition.CustomHeightMm;

    private static void Apply(PrintDocumentTemplate template, PrintSystemTemplateDefinition definition)
    {
        template.DocumentType = definition.DocumentType;
        template.PageSize = definition.PageSize;
        template.Orientation = definition.Orientation;
        template.CustomWidthMm = definition.CustomWidthMm;
        template.CustomHeightMm = definition.CustomHeightMm;
        template.LayoutSchemaJson = definition.LayoutSchemaJson;
        template.IsActive = true;
        template.VersionNumber++;
    }

    private async Task<IReadOnlyList<ProtectedRegulatoryZone>> SyncZonesAsync(PrintDocumentTemplate template, PrintSystemTemplateDefinition definition, CancellationToken cancellationToken)
    {
        var id = template.Id;
        var current = template.VersionNumber == 1
            ? []
            : await context.Set<ProtectedRegulatoryZone>().IgnoreQueryFilters().Where(z => z.TemplateId == id && z.DeletedAt == null).ToListAsync(cancellationToken).ConfigureAwait(false);
        var kept = new List<ProtectedRegulatoryZone>();
        foreach (var spec in definition.Zones)
        {
            var zone = current.Find(z => string.Equals(z.ZoneType, spec.Type, StringComparison.Ordinal));
            if (zone is null)
            {
                zone = new ProtectedRegulatoryZone { TemplateId = id, ZoneType = spec.Type };
                _ = context.Set<ProtectedRegulatoryZone>().Add(zone);
            }

            zone.LockedDimensionsMm = PrintZoneTypes.LockedDimensionsJson(spec.Type);
            zone.EnforcedFontFamily = spec.EnforcedFont;
            zone.PerforationScissorsLineEnabled = spec.PerforationScissorsLine;
            zone.IsLocked = spec.Locked;
            kept.Add(zone);
        }

        context.Set<ProtectedRegulatoryZone>().RemoveRange(current.Where(zone => !kept.Contains(zone)));
        return kept;
    }
}
