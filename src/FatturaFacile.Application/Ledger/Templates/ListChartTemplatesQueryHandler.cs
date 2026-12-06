// <copyright file="ListChartTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// Handles <see cref="ListChartTemplatesQuery"/> (Laravel "ListChartTemplatesHandler").
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="uiCopy">The UI copy reader.</param>
public sealed class ListChartTemplatesQueryHandler(IRepository<ChartAccountTemplate> templates, LedgerUiCopy uiCopy)
    : IRequestHandler<ListChartTemplatesQuery, ChartTemplateListDto>
{
    /// <inheritdoc/>
    public Task<ChartTemplateListDto> Handle(ListChartTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int Position(string key)
    {
        var index = ChartTemplateKeys.All.ToList().IndexOf(key);
        return index < 0 ? ChartTemplateKeys.All.Count : index;
    }

    private static ChartTemplateSummaryDto Summarize(ChartTemplateDefinition definition, string language)
    {
        var text = definition.Texts.GetValueOrDefault(language)
            ?? definition.Texts.GetValueOrDefault("it")
            ?? definition.Texts.GetValueOrDefault("en");
        return new ChartTemplateSummaryDto(
            definition.Key,
            definition.Standard,
            text?.Name ?? definition.Key,
            text?.Subtitle ?? string.Empty,
            text?.StatutoryReference ?? string.Empty,
            definition.Country,
            definition.Currency,
            definition.Nodes.Count,
            definition.DefaultMappings.Count,
            [],
            definition.Nodes.Count);
    }

    private async Task<ChartTemplateListDto> HandleCoreAsync(ListChartTemplatesQuery request, CancellationToken cancellationToken)
    {
        var language = ChartTemplateReader.ResolveLanguage(request.Locale.Language);
        var stored = await templates.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false);
        var summaries = stored
            .OrderBy(t => Position(t.Key))
            .ThenBy(t => t.Key, StringComparer.Ordinal)
            .Select(t => Summarize(ChartTemplateReader.Read(t), language))
            .ToList();
        var copy = await uiCopy.GetAsync(request.Locale, cancellationToken).ConfigureAwait(false);
        return new ChartTemplateListDto(summaries, copy);
    }
}
