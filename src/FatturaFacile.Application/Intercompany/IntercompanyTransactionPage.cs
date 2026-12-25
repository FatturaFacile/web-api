// <copyright file="IntercompanyTransactionPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A page of transactions and the totals of the group.
/// </summary>
/// <param name="Result">The page, or the values of a column.</param>
/// <param name="Summary">The totals over every transaction of the group.</param>
public sealed record IntercompanyTransactionPage(GridResult<IntercompanyTransactionDto> Result, IntercompanyTransactionSummaryDto Summary);
