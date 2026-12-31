// <copyright file="GetPosZReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetPosZReportQuery"/>.</summary>
/// <param name="reports">The reports.</param>
public sealed class GetPosZReportQueryHandler(IRepository<PosZReport> reports) : IRequestHandler<GetPosZReportQuery, PosZReportDto>
{
    /// <inheritdoc/>
    public Task<PosZReportDto> Handle(GetPosZReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosZReportDto> HandleCoreAsync(GetPosZReportQuery request, CancellationToken cancellationToken) =>
        PosZReportRows.From(await reports.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosZReport), request.Id));
}
