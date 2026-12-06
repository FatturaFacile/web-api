// <copyright file="AccountingTemplatePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// The lines a template yields for the inputs of the user and their totals; nothing is written.
/// </summary>
/// <param name="Lines">The lines that carry an amount.</param>
/// <param name="TotalDebit">The total debit with four decimals.</param>
/// <param name="TotalCredit">The total credit with four decimals.</param>
/// <param name="Difference">The debit minus the credit with four decimals.</param>
/// <param name="IsBalanced">Whether debit and credit are equal and positive.</param>
public sealed record AccountingTemplatePreviewDto(
    IReadOnlyList<AccountingTemplatePreviewLineDto> Lines,
    string TotalDebit,
    string TotalCredit,
    string Difference,
    bool IsBalanced);
