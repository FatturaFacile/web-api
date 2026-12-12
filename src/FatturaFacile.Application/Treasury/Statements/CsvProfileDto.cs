// <copyright file="CsvProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// A saved CSV statement profile as the API shows it (Laravel "StatementImportController::presentProfile").
/// </summary>
/// <param name="Id">The profile.</param>
/// <param name="Name">The name.</param>
/// <param name="AccountIban">The IBAN of the account, if fixed.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Delimiter">The column delimiter.</param>
/// <param name="HasHeader">Whether the first row names the columns.</param>
/// <param name="DateFormat">The format of the dates.</param>
/// <param name="DecimalSeparator">The decimal separator.</param>
/// <param name="ThousandsSeparator">The thousands separator, if any.</param>
/// <param name="Columns">The mapping of the fields to the columns.</param>
public sealed record CsvProfileDto(
    Guid Id,
    string Name,
    string? AccountIban,
    string Currency,
    string Delimiter,
    bool HasHeader,
    string DateFormat,
    string DecimalSeparator,
    string? ThousandsSeparator,
    IReadOnlyDictionary<string, string?> Columns);
