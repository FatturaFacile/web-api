// <copyright file="ListOmniTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ListOmniTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="rules">The template rules.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListOmniTemplatesQueryHandler(IRepository<OmniMessageTemplate> templates, OmniTemplates rules, IGridQuery grid)
    : IRequestHandler<ListOmniTemplatesQuery, GridResult<OmniTemplateDto>>
{
    private static readonly GridColumnMap<OmniMessageTemplate> Columns = new GridColumnMap<OmniMessageTemplate>()
        .Add("id", t => t.Id)
        .Add("account_id", t => t.AccountId)
        .Add("template_code", t => t.TemplateCode)
        .Add("locale_code", t => t.LocaleCode)
        .Add("category", t => t.Category)
        .Add("approval_status", t => t.ApprovalStatus)
        .Add("is_active", t => t.IsActive)
        .Add("created_at", t => t.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OmniTemplateDto>> Handle(ListOmniTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<OmniMessageTemplate> Filter(IQueryable<OmniMessageTemplate> source, ListOmniTemplatesQuery request)
    {
        if (request.AccountId is { } account)
        {
            source = source.Where(t => t.AccountId == account);
        }

        if (!string.IsNullOrEmpty(request.LocaleCode))
        {
            source = source.Where(t => t.LocaleCode == request.LocaleCode);
        }

        if (!string.IsNullOrEmpty(request.Category))
        {
            source = source.Where(t => t.Category == request.Category);
        }

        if (!string.IsNullOrEmpty(request.ApprovalStatus))
        {
            source = source.Where(t => t.ApprovalStatus == request.ApprovalStatus);
        }

        return request.IsActive is { } active ? source.Where(t => t.IsActive == active) : source;
    }

    private async Task<GridResult<OmniTemplateDto>> HandleCoreAsync(ListOmniTemplatesQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(templates.Query(), request).OrderBy(t => t.TemplateCode).ThenBy(t => t.LocaleCode).ThenBy(t => t.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OmniTemplateDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<OmniTemplateDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
