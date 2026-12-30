// <copyright file="GetSloReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetSloReportQuery"/>.</summary>
/// <param name="calculator">The calculator.</param>
public sealed class GetSloReportQueryHandler(SloCalculator calculator) : IRequestHandler<GetSloReportQuery, IReadOnlyList<SloReportDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SloReportDto>> Handle(GetSloReportQuery request, CancellationToken cancellationToken) =>
        calculator.ReportAsync(StatusComponents.All, cancellationToken);
}
