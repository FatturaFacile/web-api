// <copyright file="LedgerRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>A line of the analytical ledger with the type of its entry, as the reports read it.</summary>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="ProductLineId">The product line.</param>
/// <param name="CostElementType">The cost element type.</param>
/// <param name="EntryType">The type of the entry.</param>
/// <param name="Amount">The signed amount.</param>
/// <param name="PostingDate">The posting date.</param>
public sealed record LedgerRow(
    Guid? CostCenterId,
    Guid? ProfitCenterId,
    Guid? ProjectId,
    Guid? ProductLineId,
    string CostElementType,
    string EntryType,
    decimal Amount,
    DateOnly PostingDate);
