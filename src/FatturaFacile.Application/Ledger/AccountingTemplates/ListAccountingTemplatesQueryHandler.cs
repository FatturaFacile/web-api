// <copyright file="ListAccountingTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Handles <see cref="ListAccountingTemplatesQuery"/> (Laravel "AccountingTemplateController@index").
/// </summary>
/// <param name="templates">The template repository.</param>
public sealed class ListAccountingTemplatesQueryHandler(IRepository<AccountingTemplate> templates)
    : IRequestHandler<ListAccountingTemplatesQuery, IReadOnlyList<AccountingTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountingTemplateDto>> Handle(ListAccountingTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AccountingTemplateDto>> HandleCoreAsync(ListAccountingTemplatesQuery request, CancellationToken cancellationToken)
    {
        var category = string.IsNullOrEmpty(request.Category) ? null : request.Category;
        var rows = await templates.ListAsync(t => t.IsActive && (category == null || t.Category == category), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.Code, StringComparer.Ordinal).Select(t => AccountingTemplatePresenter.ToDto(t, request.Locale))];
    }
}
