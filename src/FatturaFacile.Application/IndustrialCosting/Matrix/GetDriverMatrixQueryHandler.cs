// <copyright file="GetDriverMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>Handles <see cref="GetDriverMatrixQuery"/>.</summary>
/// <param name="cells">The cells.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetDriverMatrixQueryHandler(IRepository<DriverMatrixCell> cells, TimeProvider clock, IMapper mapper)
    : IRequestHandler<GetDriverMatrixQuery, IReadOnlyList<DriverMatrixCellDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DriverMatrixCellDto>> Handle(GetDriverMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DriverMatrixCellDto>> HandleCoreAsync(GetDriverMatrixQuery request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var year = request.Year ?? now.Year;
        var month = request.Month ?? now.Month;
        var rows = await cells.ListAsync(c => c.PeriodYear == year && c.PeriodMonth == month, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.Id).Select(mapper.Map<DriverMatrixCellDto>)];
    }
}
