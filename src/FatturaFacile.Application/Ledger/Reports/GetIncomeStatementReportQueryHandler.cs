// <copyright file="GetIncomeStatementReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Handles <see cref="GetIncomeStatementReportQuery"/>.
/// </summary>
/// <param name="service">The income statement service.</param>
public sealed class GetIncomeStatementReportQueryHandler(IncomeStatementReportService service) : IRequestHandler<GetIncomeStatementReportQuery, IncomeStatementReportDto>
{
    /// <inheritdoc/>
    public Task<IncomeStatementReportDto> Handle(GetIncomeStatementReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.BuildAsync(request, cancellationToken);
    }
}
