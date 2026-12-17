// <copyright file="ListProceduresQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="ListProceduresQuery"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListProceduresQueryHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, IGridQuery gridQuery) : IRequestHandler<ListProceduresQuery, GridResult<ProcedureDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ProcedureDto>> Handle(ListProceduresQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProcedureDto>> HandleCoreAsync(ListProceduresQuery request, CancellationToken cancellationToken)
    {
        var query = procedures.Query();
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.Code is { } code)
        {
            query = query.Where(x => x.Code == code);
        }

        if (request.Effective)
        {
            query = query.Where(x => x.Status == QualityVocabulary.Approved);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(x => x.Code).ThenBy(x => x.Version), ProcedureListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(book.Describe);
    }
}
