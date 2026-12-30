// <copyright file="IStatementStatistics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Reads the statement statistics of the database.</summary>
public interface IStatementStatistics
{
    /// <summary>The statements with the highest average duration.</summary>
    /// <param name="limit">The most statements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report; the hint is left to the caller.</returns>
    public Task<StatementReportDto> TopAsync(int limit, CancellationToken cancellationToken);
}
