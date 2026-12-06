// <copyright file="YearEndReversalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The request to reverse the year-end entries of a reopened year.
/// </summary>
/// <param name="Year">The reopened fiscal year.</param>
/// <param name="ClosingJournalId">The closing entry of the last completed closing run, if it posted one.</param>
/// <param name="Reason">The reason the year was reopened.</param>
/// <param name="Actor">The user who reopens the year.</param>
public sealed record YearEndReversalRequest(FiscalYear Year, Guid? ClosingJournalId, string Reason, Guid Actor);
