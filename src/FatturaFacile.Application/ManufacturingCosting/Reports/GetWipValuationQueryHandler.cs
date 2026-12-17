// <copyright file="GetWipValuationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Handles <see cref="GetWipValuationQuery"/>.</summary>
/// <param name="builder">The reports.</param>
public sealed class GetWipValuationQueryHandler(CostingReportBuilder builder) : IRequestHandler<GetWipValuationQuery, WipSchedule>
{
    /// <inheritdoc/>
    public Task<WipSchedule> Handle(GetWipValuationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.WipAsync(request.Filter, cancellationToken);
    }
}
