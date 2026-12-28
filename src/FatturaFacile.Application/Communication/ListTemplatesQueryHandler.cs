// <copyright file="ListTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="rules">The template rules.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListTemplatesQueryHandler(IRepository<CommunicationTemplate> templates, CommunicationTemplates rules, IGridQuery grid)
    : IRequestHandler<ListTemplatesQuery, GridResult<CommunicationTemplateDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<CommunicationTemplate> Columns = new GridColumnMap<CommunicationTemplate>()
        .Add("id", t => t.Id)
        .Add("code", t => t.Code)
        .Add("channel", t => t.Channel)
        .Add("locale", t => t.Locale)
        .Add("subject", t => t.Subject)
        .Add("is_active", t => t.IsActive)
        .Add("created_at", t => t.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<CommunicationTemplateDto>> Handle(ListTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CommunicationTemplateDto>> HandleCoreAsync(ListTemplatesQuery request, CancellationToken cancellationToken)
    {
        var source = templates.Query();
        if (!string.IsNullOrEmpty(request.Code))
        {
            source = source.Where(t => t.Code == request.Code);
        }

        if (!string.IsNullOrEmpty(request.Channel))
        {
            source = source.Where(t => t.Channel == request.Channel);
        }

        if (!string.IsNullOrEmpty(request.Locale))
        {
            var locale = CommunicationRules.NormalizeLocale(request.Locale) ?? request.Locale;
            source = source.Where(t => t.Locale == locale);
        }

        var ordered = source.OrderBy(t => t.Code).ThenBy(t => t.Channel).ThenBy(t => t.Locale).ThenBy(t => t.Id);
        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(ordered, Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<CommunicationTemplateDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<CommunicationTemplateDto>([.. page.Items.Select(rules.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
