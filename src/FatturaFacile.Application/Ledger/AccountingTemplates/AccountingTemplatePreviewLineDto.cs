// <copyright file="AccountingTemplatePreviewLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// A journal line a template yields for the inputs of the user.
/// </summary>
/// <param name="LineNumber">The position among the lines that carry an amount, from 1.</param>
/// <param name="AccountId">The account identifier.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="DebitAmount">The debit amount with four decimals.</param>
/// <param name="CreditAmount">The credit amount with four decimals.</param>
/// <param name="Description">The line description, when any.</param>
/// <param name="CostCenterId">The cost center, when any.</param>
/// <param name="TemplateLine">The position of the line in the template, from 1.</param>
public sealed record AccountingTemplatePreviewLineDto(
    int LineNumber,
    Guid AccountId,
    string AccountCode,
    string AccountName,
    string DebitAmount,
    string CreditAmount,
    string? Description,
    Guid? CostCenterId,
    int TemplateLine);
