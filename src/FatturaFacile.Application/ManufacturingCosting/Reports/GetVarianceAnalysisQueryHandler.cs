// <copyright file="GetVarianceAnalysisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Handles <see cref="GetVarianceAnalysisQuery"/>.</summary>
/// <param name="builder">The reports.</param>
public sealed class GetVarianceAnalysisQueryHandler(CostingReportBuilder builder) : IRequestHandler<GetVarianceAnalysisQuery, VarianceReport>
{
    /// <inheritdoc/>
    public Task<VarianceReport> Handle(GetVarianceAnalysisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(request.Filter, cancellationToken);
    }
}
