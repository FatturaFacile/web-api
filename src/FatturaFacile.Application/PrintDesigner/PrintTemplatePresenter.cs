// <copyright file="PrintTemplatePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Builds the DTOs of a print template, with the translated names of the system templates.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="texts">The texts.</param>
/// <param name="validation">The template validation.</param>
public sealed class PrintTemplatePresenter(IMapper mapper, PrintDesignerTexts texts, PrintTemplateValidation validation)
{
    /// <summary>Builds the summary of a template.</summary>
    /// <param name="template">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public Task<PrintTemplateSummaryDto> SummaryAsync(PrintDocumentTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return SummaryCoreAsync(template, cancellationToken);
    }

    /// <summary>Builds the detail of a template.</summary>
    /// <param name="state">The template with its zones and versions.</param>
    /// <param name="bindingFields">The tree of binding fields, when the route sends it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detail.</returns>
    public Task<PrintTemplateDetailDto> DetailAsync(PrintTemplateState state, IReadOnlyList<PrintBindingCategoryDto>? bindingFields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(state);
        return DetailCoreAsync(state, bindingFields, cancellationToken);
    }

    /// <summary>Builds the version history of a template, the latest version first.</summary>
    /// <param name="state">The template with its zones and versions.</param>
    /// <returns>The versions with the elements added, removed and changed since the previous one.</returns>
    public IReadOnlyList<PrintTemplateVersionDto> Versions(PrintTemplateState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return History(state);
    }

    /// <summary>Builds the detail of a version of a template.</summary>
    /// <param name="state">The template with its zones and versions.</param>
    /// <param name="versionNumber">The number of the version.</param>
    /// <returns>The version with its snapshot.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The template has no such version.</exception>
    public PrintTemplateVersionDetailDto Version(PrintTemplateState state, int versionNumber)
    {
        ArgumentNullException.ThrowIfNull(state);
        var ordered = Ordered(state);
        var index = ordered.FindIndex(v => v.VersionNumber == versionNumber);
        return index < 0
            ? throw PrintDesignerErrors.VersionNotFound()
            : mapper.Map<PrintTemplateVersionDetailDto>(ordered[index]) with { Diff = DiffOf(ordered, index) };
    }

    private static List<PrintDocumentTemplateVersion> Ordered(PrintTemplateState state) => [.. state.Versions.OrderByDescending(v => v.VersionNumber)];

    private static PrintLayoutDiffCounts DiffOf(List<PrintDocumentTemplateVersion> ordered, int index) =>
        PrintLayoutDiff.Counts(index + 1 < ordered.Count ? PrintTemplateJson.Read(ordered[index + 1].LayoutSchemaJson) : null, PrintTemplateJson.Read(ordered[index].LayoutSchemaJson));

    private List<PrintTemplateVersionDto> History(PrintTemplateState state)
    {
        var ordered = Ordered(state);
        return [.. ordered.Select((version, index) => mapper.Map<PrintTemplateVersionDto>(version) with { Diff = DiffOf(ordered, index) })];
    }

    private async Task<PrintTemplateSummaryDto> SummaryCoreAsync(PrintDocumentTemplate template, CancellationToken cancellationToken) =>
        mapper.Map<PrintTemplateSummaryDto>(template) with
        {
            Name = await texts.NameAsync(template, cancellationToken).ConfigureAwait(false),
            Description = await texts.DescriptionAsync(template, cancellationToken).ConfigureAwait(false),
        };

    private async Task<PrintTemplateDetailDto> DetailCoreAsync(PrintTemplateState state, IReadOnlyList<PrintBindingCategoryDto>? bindingFields, CancellationToken cancellationToken)
    {
        var template = state.Template;
        var inspection = await validation.InspectAsync(PrintTemplateDraft.FromTemplate(state), cancellationToken).ConfigureAwait(false);
        var history = History(state);
        return mapper.Map<PrintTemplateDetailDto>(template) with
        {
            Name = await texts.NameAsync(template, cancellationToken).ConfigureAwait(false),
            Description = await texts.DescriptionAsync(template, cancellationToken).ConfigureAwait(false),
            Compliance = inspection.Compliance,
            ProtectedZones = [.. state.Zones.Select(mapper.Map<PrintTemplateZoneDto>)],
            Versions = history,
            BindingFields = bindingFields,
        };
    }
}
