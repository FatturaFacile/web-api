// <copyright file="ReportPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>
/// Checks a whole definition against what the caller may see. The same code checks on save and again on every run, so a
/// field the caller cannot see is refused whoever saved the report.
/// </summary>
/// <param name="catalog">The datasets.</param>
public sealed class ReportPlanner(SemanticCatalog catalog)
{
    /// <summary>Builds the plan.</summary>
    /// <param name="document">The definition.</param>
    /// <param name="specPrefix">The prefix of the error keys of the specification.</param>
    /// <param name="requirePivot">Whether a pivot is needed even without a layout or calculated measures.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="RequestValidationException">When something is not allowed.</exception>
    public Task<ReportPlan> BuildAsync(ReportDocument document, string specPrefix, bool requirePivot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return BuildCoreAsync(document, specPrefix, requirePivot, cancellationToken);
    }

    private static bool Flag(JsonElement? layout, string name) => JsonShapes.Property(layout, name)?.ValueKind != JsonValueKind.False;

    private async Task<ReportPlan> BuildCoreAsync(ReportDocument document, string specPrefix, bool requirePivot, CancellationToken cancellationToken)
    {
        if (document.Dataset is null || !catalog.Contains(document.Dataset))
        {
            throw RequestValidationException.ForField("dataset", "The selected dataset is invalid.");
        }

        var (source, dataset) = await catalog.ReadableAsync(document.Dataset, cancellationToken).ConfigureAwait(false);
        var errors = new SpecErrors();
        var rows = PivotDefinitionParser.Shelf(document.Pivot, "rows", errors);
        var columns = PivotDefinitionParser.Shelf(document.Pivot, "columns", errors);
        errors.ThrowIfAny();
        var hasLayout = rows.Count + columns.Count > 0;
        var spec = ReportSpecParser.Parse(document.Spec, dataset, specPrefix, hasLayout ? [.. rows, .. columns] : null);

        var calculated = CalculatedFields.Parse(
            document.CalculatedFields,
            spec.Measures,
            [.. dataset.Dimensions.Select(d => d.Key)],
            errors);
        errors.ThrowIfAny();
        if (!hasLayout && !requirePivot && calculated.Count == 0)
        {
            return new ReportPlan(source, dataset, spec, Pivot: null, calculated, HasLayout: false);
        }

        // Without a layout of its own the pivot lists the groupings of the specification as rows.
        var layout = hasLayout
            ? new PivotLayout(rows, columns, Flag(document.Pivot, "subtotals"), Flag(document.Pivot, "grand_totals"))
            : new PivotLayout([.. spec.Dimensions.Select(d => d.Token)], [], requirePivot, GrandTotals: true);
        var (formatting, chart) = PivotDefinitionParser.Presentation(
            document.ConditionalFormatting,
            document.ChartConfig,
            [.. spec.Measures, .. calculated.Select(f => f.Key)],
            [.. spec.Dimensions.Select(d => d.Key)],
            errors);
        errors.ThrowIfAny();
        return new ReportPlan(source, dataset, spec, new PivotDefinition(layout, formatting, chart), calculated, hasLayout);
    }
}
