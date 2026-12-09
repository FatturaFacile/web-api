// <copyright file="StatementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// A statement line as the client sees it.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="EntryId">The ledger entry.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="Role">The role of the entry.</param>
/// <param name="AccrualBasis">The accrual basis of the entry.</param>
/// <param name="BaseAmount">The base amount, as text with two decimals.</param>
/// <param name="Rate">The rate, as text with four decimals.</param>
/// <param name="CommissionAmount">The commission, as text with two decimals.</param>
public sealed record StatementLineDto(
    Guid Id,
    Guid EntryId,
    Guid InvoiceId,
    string? InvoiceNumber,
    DateOnly? InvoiceDate,
    string? CustomerName,
    string Role,
    string AccrualBasis,
    string BaseAmount,
    string? Rate,
    string CommissionAmount)
{
    /// <summary>Builds the answer for a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The answer.</returns>
    public static StatementLineDto From(StatementLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new StatementLineDto(
            line.Id,
            line.EntryId,
            line.InvoiceId,
            line.InvoiceNumber,
            line.InvoiceDate,
            line.CustomerName,
            line.Role,
            line.AccrualBasis,
            DecimalText.Format(line.BaseAmount, DecimalText.AmountScale),
            DecimalText.FormatOrNull(line.Rate, DecimalText.RateScale),
            DecimalText.Format(line.CommissionAmount, DecimalText.AmountScale));
    }
}
