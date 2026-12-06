// <copyright file="GetAccountingTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Handles <see cref="GetAccountingTemplateQuery"/> (Laravel "AccountingTemplateController@show").
/// </summary>
/// <param name="templates">The template repository.</param>
public sealed class GetAccountingTemplateQueryHandler(IRepository<AccountingTemplate> templates)
    : IRequestHandler<GetAccountingTemplateQuery, AccountingTemplateDto>
{
    /// <inheritdoc/>
    public Task<AccountingTemplateDto> Handle(GetAccountingTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountingTemplateDto> HandleCoreAsync(GetAccountingTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AccountingTemplateErrors.Missing();
        return AccountingTemplatePresenter.ToDto(template, request.Locale);
    }
}
