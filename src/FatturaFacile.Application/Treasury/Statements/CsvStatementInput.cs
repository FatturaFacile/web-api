// <copyright file="CsvStatementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// The inline CSV mapping of a statement upload, as the form sent it (the validator answers like the Laravel form request).
/// </summary>
/// <param name="AccountIban">The IBAN of the account of the statement.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Delimiter">The column delimiter.</param>
/// <param name="HasHeader">Whether the first row names the columns, as it was sent.</param>
/// <param name="DateFormat">The format of the dates.</param>
/// <param name="DecimalSeparator">The decimal separator.</param>
/// <param name="ThousandsSeparator">The thousands separator.</param>
/// <param name="Columns">The mapping of the fields to the columns.</param>
public sealed record CsvStatementInput(
    string? AccountIban,
    string? Currency,
    string? Delimiter,
    string? HasHeader,
    string? DateFormat,
    string? DecimalSeparator,
    string? ThousandsSeparator,
    IReadOnlyDictionary<string, string>? Columns);
