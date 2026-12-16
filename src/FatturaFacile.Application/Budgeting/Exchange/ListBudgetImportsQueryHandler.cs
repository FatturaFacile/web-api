// <copyright file="ListBudgetImportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Handles <see cref="ListBudgetImportsQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="imports">The imports.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetImportsQueryHandler(IRepository<BudgetVersion> versions, IRepository<BudgetImport> imports, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetImportsQuery, GridResult<BudgetImportDto>>
{
    private static readonly GridColumnMap<BudgetImport> Columns = new GridColumnMap<BudgetImport>()
        .Add("file_name", i => i.FileName)
        .Add("status", i => i.Status);

    /// <inheritdoc/>
    public Task<GridResult<BudgetImportDto>> Handle(ListBudgetImportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetImportDto>> HandleCoreAsync(ListBudgetImportsQuery request, CancellationToken cancellationToken)
    {
        var versionId = request.VersionId;
        if (!await versions.AnyAsync(v => v.Id == versionId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.VersionNotFound();
        }

        // The identifiers are UUIDv7, so ordering by them is ordering by creation.
        var selection = imports.Query().Where(i => i.VersionId == versionId).OrderByDescending(i => i.Id);
        var result = await gridQuery.ExecuteAsync(selection, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetImportDto>);
    }
}
