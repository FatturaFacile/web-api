// <copyright file="GetConsolidatedIncomeStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetConsolidatedIncomeStatementQuery"/>.
/// </summary>
/// <param name="statements">The consolidated statements.</param>
public sealed class GetConsolidatedIncomeStatementQueryHandler(ConsolidatedStatementService statements)
    : IRequestHandler<GetConsolidatedIncomeStatementQuery, IncomeStatementReportDto>
{
    /// <inheritdoc/>
    public Task<IncomeStatementReportDto> Handle(GetConsolidatedIncomeStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return statements.IncomeStatementAsync(request.RunId, cancellationToken);
    }
}
