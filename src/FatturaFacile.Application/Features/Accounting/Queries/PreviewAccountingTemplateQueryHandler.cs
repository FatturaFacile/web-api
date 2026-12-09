// <copyright file="PreviewAccountingTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Queries;

/// <summary>
/// Hydrates a template against the module chart of accounts.
/// </summary>
/// <param name="accounts">The ledger account repository.</param>
public sealed class PreviewAccountingTemplateQueryHandler(IRepository<LedgerAccount> accounts) : IRequestHandler<PreviewAccountingTemplateQuery, TemplatePreview>
{
    /// <inheritdoc/>
    public Task<TemplatePreview> Handle(PreviewAccountingTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return Task.FromResult(TemplateEngine.Preview(request.Template, request.Input, LedgerAccounts.Load(accounts)));
    }
}
