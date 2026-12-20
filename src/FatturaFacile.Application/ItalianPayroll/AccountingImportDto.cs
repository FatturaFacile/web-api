// <copyright file="AccountingImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The accounting figures that were recorded for a month.</summary>
/// <param name="Id">The identifier of the import.</param>
/// <param name="GlJournalEntryId">The journal entry the figures were posted in (null when every figure is zero).</param>
/// <param name="NetPayable">The net salaries payable, with two decimals.</param>
public sealed record AccountingImportDto(Guid Id, Guid? GlJournalEntryId, string NetPayable);
