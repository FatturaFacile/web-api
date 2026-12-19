// <copyright file="PrintTemplateValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Validates a template before it is stored or previewed: sheet and zones, the layout structure with the binding and expression whitelist, and the
/// regulatory strategies (Swiss QR-bill style guide, Italian courtesy copy and DDT).
/// </summary>
/// <param name="fields">The binding fields.</param>
/// <param name="texts">The texts.</param>
public sealed class PrintTemplateValidation(IRepository<TemplateDataBindingField> fields, PrintDesignerTexts texts)
{
    private static readonly string[] StructuralCodes = ["layout_elements_missing", "element_geometry_invalid", "element_type_invalid"];

    private static readonly string[] SwissQrBillDocuments = [PrintDocumentTypes.Invoice, PrintDocumentTypes.Quote, PrintDocumentTypes.DunningLetter];

    private readonly PrintLayoutSchemaValidator _layouts = new();

    /// <summary>Inspects a draft.</summary>
    /// <param name="draft">The draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The violations, the warnings and the compliance badges.</returns>
    public Task<PrintInspection> InspectAsync(PrintTemplateDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return InspectCoreAsync(draft, cancellationToken);
    }

    /// <summary>Fails when a draft breaks a blocking rule.</summary>
    /// <param name="draft">The draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the draft is compliant.</returns>
    public Task AssertCompliantAsync(PrintTemplateDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return AssertCompliantCoreAsync(draft, cancellationToken);
    }

    /// <summary>Gets the data paths a template of a document type may use: the standard fields plus the calculated fields of the company.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paths.</returns>
    public async Task<IReadOnlySet<string>> AllowedPathsAsync(string documentType, CancellationToken cancellationToken)
    {
        var custom = await fields.ListAsync(
            field => !field.IsSystem && (field.DocumentType == PrintBindingCatalog.AllDocuments || field.DocumentType == documentType),
            cancellationToken).ConfigureAwait(false);
        var paths = new HashSet<string>(PrintBindingCatalog.Paths, StringComparer.Ordinal);
        paths.UnionWith(custom.Select(field => field.Path));
        return paths;
    }

    private static PrintComplianceContext Context(PrintTemplateDraft draft) => new(draft.DocumentType, draft.Geometry, draft.Layout, draft.Zones);

    private static List<PrintLayoutViolation> SheetViolations(PrintTemplateDraft draft)
    {
        var violations = new List<PrintLayoutViolation>();
        var customSheet = string.Equals(draft.PageSize, PrintPageSizes.CustomLabel, StringComparison.Ordinal);
        if (customSheet && !HasValidCustomSize(draft))
        {
            violations.Add(PrintLayoutViolation.Error("custom_dimensions_required"));
        }

        foreach (var zone in draft.Zones.Where(zone => !ZoneApplies(zone.Type, draft.DocumentType)))
        {
            violations.Add(PrintLayoutViolation.ErrorInZone("zone_not_applicable", zone.Type, ("zone", zone.Type), ("document_type", draft.DocumentType)));
        }

        return violations;
    }

    private static bool HasValidCustomSize(PrintTemplateDraft draft) =>
        draft.CustomWidthMm is >= 20m and <= 500m && draft.CustomHeightMm is >= 20m and <= 1000m;

    private static bool ZoneApplies(string zone, string documentType) => string.Equals(zone, PrintZoneTypes.SwissQrBill, StringComparison.Ordinal)
        ? SwissQrBillDocuments.Contains(documentType, StringComparer.Ordinal)
        : string.Equals(documentType, PrintDocumentTypes.Invoice, StringComparison.Ordinal);

    private async Task<PrintInspection> InspectCoreAsync(PrintTemplateDraft draft, CancellationToken cancellationToken)
    {
        var violations = await ViolationsAsync(draft, cancellationToken).ConfigureAwait(false);
        var errors = violations.Where(violation => violation.IsError).ToList();
        var warnings = violations.Where(violation => !violation.IsError).ToList();
        return new PrintInspection(errors, warnings, PrintLayoutComplianceChecker.Badges(Context(draft), violations));
    }

    private async Task AssertCompliantCoreAsync(PrintTemplateDraft draft, CancellationToken cancellationToken)
    {
        var violations = await ViolationsAsync(draft, cancellationToken).ConfigureAwait(false);
        var errors = violations.Where(violation => violation.IsError).ToList();
        if (errors.Count > 0)
        {
            throw new PrintLayoutNotCompliantException(await texts.ViolationsAsync(errors, cancellationToken).ConfigureAwait(false));
        }
    }

    private async Task<List<PrintLayoutViolation>> ViolationsAsync(PrintTemplateDraft draft, CancellationToken cancellationToken)
    {
        var violations = SheetViolations(draft);
        var allowed = await AllowedPathsAsync(draft.DocumentType, cancellationToken).ConfigureAwait(false);
        violations.AddRange(_layouts.Validate(draft.Layout, draft.Geometry, allowed, draft.Css));

        // Compliance reads positions: skip it when the structure is already broken.
        var structural = violations.Exists(violation => violation.IsError && StructuralCodes.Contains(violation.Code, StringComparer.Ordinal));
        if (!structural)
        {
            violations.AddRange(PrintLayoutComplianceChecker.Standard.Check(Context(draft)));
        }

        return violations;
    }
}
