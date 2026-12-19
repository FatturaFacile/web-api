// <copyright file="ListShortTimeCasesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListShortTimeCasesQuery"/>.</summary>
/// <param name="cases">The cases.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="claims">The finder and presenter of the cases and claims.</param>
public sealed class ListShortTimeCasesQueryHandler(IRepository<PayrollShortTimeCase> cases, IGridQuery gridQuery, ShortTimeClaims claims)
    : IRequestHandler<ListShortTimeCasesQuery, GridResult<PayrollShortTimeCaseDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollShortTimeCaseDto>> Handle(ListShortTimeCasesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollShortTimeCaseDto>> HandleCoreAsync(ListShortTimeCasesQuery request, CancellationToken cancellationToken)
    {
        var ordered = cases.Query().OrderByDescending(c => c.StartsOn).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.ShortTimeCases, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = await claims.PresentCasesAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false);
        return result.Map(c => presented[c.Id]);
    }
}
