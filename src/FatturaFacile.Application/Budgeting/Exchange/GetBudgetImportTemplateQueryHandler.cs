// <copyright file="GetBudgetImportTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Handles <see cref="GetBudgetImportTemplateQuery"/>.</summary>
/// <param name="versions">The versions.</param>
public sealed class GetBudgetImportTemplateQueryHandler(IRepository<BudgetVersion> versions) : IRequestHandler<GetBudgetImportTemplateQuery, BudgetFileDto>
{
    /// <inheritdoc/>
    public Task<BudgetFileDto> Handle(GetBudgetImportTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetFileDto> HandleCoreAsync(GetBudgetImportTemplateQuery request, CancellationToken cancellationToken)
    {
        var versionId = request.VersionId;
        if (!await versions.AnyAsync(v => v.Id == versionId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.VersionNotFound();
        }

        object?[] example = ["6000", "CC-100", string.Empty, 1, 1000m, 10m, 100m, string.Empty];
        var workbook = new XlsxWorkbookWriter().AddSheet("Budget", BudgetImportFile.Columns, [example]).ToArray();
        return new BudgetFileDto(workbook, "budget-import-template.xlsx");
    }
}
