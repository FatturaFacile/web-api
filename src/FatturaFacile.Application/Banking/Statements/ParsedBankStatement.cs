// <copyright file="ParsedBankStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// A camt statement read from a file: its header and its movements.
/// </summary>
/// <param name="SourceFormat">"camt053" or "camt054".</param>
/// <param name="AccountIban">The IBAN of the account (without spaces).</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="StatementDate">The date of the statement.</param>
/// <param name="OpeningBalance">The opening balance, when stated.</param>
/// <param name="ClosingBalance">The closing balance, when stated.</param>
/// <param name="Lines">The movements, in the order of the file.</param>
public sealed record ParsedBankStatement(
    string SourceFormat,
    string AccountIban,
    string Currency,
    DateOnly StatementDate,
    decimal? OpeningBalance,
    decimal? ClosingBalance,
    IReadOnlyList<ParsedBankLine> Lines);
