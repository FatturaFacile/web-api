// <copyright file="ListCadImportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Lists the import sessions.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListCadImportsQueryHandler(IRepository<CadImportSession> sessions, CadImportReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListCadImportsQuery, GridResult<CadImportDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CadImportDto>> Handle(ListCadImportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CadImportDto>> HandleCoreAsync(ListCadImportsQuery request, CancellationToken cancellationToken)
    {
        var ordered = sessions.Query().OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, CadImportListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new CadImportDto());
        }

        var described = await reader.DescribeAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        var byId = described.ToDictionary(d => d.Id);
        return result.Map(s => byId[s.Id]);
    }
}
