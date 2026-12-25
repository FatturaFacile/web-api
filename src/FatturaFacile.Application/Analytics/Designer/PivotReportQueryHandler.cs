// <copyright file="PivotReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Builds the matrix of a report that is not saved.</summary>
/// <param name="runner">The runner.</param>
public sealed class PivotReportQueryHandler(PivotRunner runner) : IRequestHandler<PivotReportQuery, PivotResultDto>
{
    /// <inheritdoc/>
    public Task<PivotResultDto> Handle(PivotReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return runner.RunAsync(request.Document, "spec.", cancellationToken);
    }
}
