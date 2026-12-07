// <copyright file="ReportFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Ledger.Closing;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// What a report reads: one book and, optionally, the postings of one cost center, profit center or project.
/// </summary>
/// <param name="LedgerType">The book: statutory, tax or ifrs.</param>
/// <param name="CostCenterId">The cost center the postings are limited to.</param>
/// <param name="ProfitCenterId">The profit center the postings are limited to.</param>
/// <param name="ProjectId">The project the postings are limited to.</param>
public sealed record ReportFilter(string LedgerType, Guid? CostCenterId, Guid? ProfitCenterId, Guid? ProjectId)
{
    /// <summary>
    /// Builds the filter of a request: the book is resolved from its name or code, the statutory book when it is missing.
    /// </summary>
    /// <param name="ledger">The requested book.</param>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="profitCenterId">The profit center.</param>
    /// <param name="projectId">The project.</param>
    /// <returns>The filter.</returns>
    public static ReportFilter From(string? ledger, Guid? costCenterId, Guid? profitCenterId, Guid? projectId) =>
        new(ClosingLedgerBooks.Resolve(ledger).ToApiName(), costCenterId, profitCenterId, projectId);
}
