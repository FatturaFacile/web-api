// <copyright file="JournalLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A journal line as the API returns it (Laravel "JournalLineResource"): the amounts are numbers, like the "float" casts of Laravel.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="LineNumber">The number of the line.</param>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="PartnerType">The partner type.</param>
/// <param name="PartnerId">The partner.</param>
/// <param name="Description">The description.</param>
/// <param name="DebitAmount">The debit in the transaction currency.</param>
/// <param name="CreditAmount">The credit in the transaction currency.</param>
/// <param name="Currency">The transaction currency.</param>
/// <param name="ExchangeRate">The exchange rate.</param>
/// <param name="AmountInFunctionalCurrency">The amount in the accounting currency.</param>
/// <param name="FunctionalDebit">The debit in the accounting currency.</param>
/// <param name="FunctionalCredit">The credit in the accounting currency.</param>
/// <param name="CompetenceStartDate">The first day of the period of competence.</param>
/// <param name="CompetenceEndDate">The last day of the period of competence.</param>
public sealed record JournalLineDto(
    Guid Id,
    int LineNumber,
    Guid AccountId,
    Guid? CostCenterId,
    Guid? ProfitCenterId,
    Guid? ProjectId,
    string? PartnerType,
    Guid? PartnerId,
    string Description,
    double DebitAmount,
    double CreditAmount,
    string Currency,
    double ExchangeRate,
    double AmountInFunctionalCurrency,
    double? FunctionalDebit,
    double? FunctionalCredit,
    string? CompetenceStartDate,
    string? CompetenceEndDate)
{
    /// <summary>
    /// Builds the DTO of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The DTO.</returns>
    public static JournalLineDto From(JournalLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new JournalLineDto(
            line.Id,
            line.LineNumber,
            line.AccountId,
            line.CostCenterId,
            line.ProfitCenterId,
            line.ProjectId,
            line.PartnerType,
            line.PartnerId,
            line.Description,
            (double)line.DebitAmount,
            (double)line.CreditAmount,
            line.Currency,
            (double)line.ExchangeRate,
            (double)line.AmountInFunctionalCurrency,
            line.FunctionalDebit is { } debit ? (double)debit : null,
            line.FunctionalCredit is { } credit ? (double)credit : null,
            line.CompetenceStartDate is { } start ? LedgerDateFormat.Day(start) : null,
            line.CompetenceEndDate is { } end ? LedgerDateFormat.Day(end) : null);
    }
}
