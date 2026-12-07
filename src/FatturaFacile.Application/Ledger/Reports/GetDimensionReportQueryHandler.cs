// <copyright file="GetDimensionReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Handles <see cref="GetDimensionReportQuery"/>.
/// </summary>
/// <param name="service">The dimension report service.</param>
public sealed class GetDimensionReportQueryHandler(DimensionReportService service) : IRequestHandler<GetDimensionReportQuery, DimensionReportDto>
{
    /// <inheritdoc/>
    public Task<DimensionReportDto> Handle(GetDimensionReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.BuildAsync(request.Dimension!, request.From!.Value, request.To!.Value, cancellationToken);
    }
}
