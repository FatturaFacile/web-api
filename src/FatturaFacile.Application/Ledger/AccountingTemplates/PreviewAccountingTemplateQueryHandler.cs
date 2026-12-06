// <copyright file="PreviewAccountingTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Handles <see cref="PreviewAccountingTemplateQuery"/> (Laravel "AccountingTemplateController@preview").
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="engine">The template engine.</param>
public sealed class PreviewAccountingTemplateQueryHandler(IRepository<AccountingTemplate> templates, AccountingTemplateEngine engine)
    : IRequestHandler<PreviewAccountingTemplateQuery, AccountingTemplatePreviewDto>
{
    /// <inheritdoc/>
    public Task<AccountingTemplatePreviewDto> Handle(PreviewAccountingTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountingTemplatePreviewDto> HandleCoreAsync(PreviewAccountingTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AccountingTemplateErrors.Missing();
        return await engine.PreviewAsync(template, request, cancellationToken).ConfigureAwait(false);
    }
}
