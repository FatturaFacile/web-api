// <copyright file="GetConsolidatedTrialBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetConsolidatedTrialBalanceQuery"/>.
/// </summary>
/// <param name="statements">The consolidated statements.</param>
public sealed class GetConsolidatedTrialBalanceQueryHandler(ConsolidatedStatementService statements)
    : IRequestHandler<GetConsolidatedTrialBalanceQuery, TrialBalanceReportDto>
{
    /// <inheritdoc/>
    public Task<TrialBalanceReportDto> Handle(GetConsolidatedTrialBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return statements.TrialBalanceAsync(request.RunId, cancellationToken);
    }
}
