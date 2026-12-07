// <copyright file="GetConsolidatedBalanceSheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetConsolidatedBalanceSheetQuery"/>.
/// </summary>
/// <param name="statements">The consolidated statements.</param>
public sealed class GetConsolidatedBalanceSheetQueryHandler(ConsolidatedStatementService statements)
    : IRequestHandler<GetConsolidatedBalanceSheetQuery, BalanceSheetReportDto>
{
    /// <inheritdoc/>
    public Task<BalanceSheetReportDto> Handle(GetConsolidatedBalanceSheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return statements.BalanceSheetAsync(request.RunId, cancellationToken);
    }
}
