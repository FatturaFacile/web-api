// <copyright file="CsvStatementMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The deterministic description of the CSV export of a bank (Laravel "CsvStatementMapping"): the delimiter, the date and number formats
/// and which column carries which field. The columns are header names (case-insensitive) when the file has a header row, otherwise
/// 1-based positions. Either "amount" (signed, a negative one is a debit) or "debit" and "credit" must be mapped.
/// </summary>
/// <param name="Columns">The field names, with the header name or the 1-based position of their column.</param>
/// <param name="AccountIban">The IBAN of the account the statement belongs to.</param>
/// <param name="Currency">The currency of the statement.</param>
/// <param name="Delimiter">The column delimiter.</param>
/// <param name="HasHeader">Whether the first row names the columns.</param>
/// <param name="DateFormat">The format of the dates, a PHP style pattern such as "d/m/Y".</param>
/// <param name="DecimalSeparator">The decimal separator.</param>
/// <param name="ThousandsSeparator">The thousands separator, if any.</param>
public sealed record CsvStatementMapping(
    IReadOnlyDictionary<string, string> Columns,
    string AccountIban,
    string Currency,
    string Delimiter,
    bool HasHeader,
    string DateFormat,
    string DecimalSeparator,
    string? ThousandsSeparator)
{
    /// <summary>The default column delimiter.</summary>
    public const string DefaultDelimiter = ";";

    /// <summary>The default date format.</summary>
    public const string DefaultDateFormat = "d/m/Y";

    /// <summary>The default decimal separator.</summary>
    public const string DefaultDecimalSeparator = ",";

    /// <summary>The default thousands separator.</summary>
    public const string DefaultThousandsSeparator = ".";

    /// <summary>The default currency.</summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>Gets the fields a column can be mapped to.</summary>
    public static IReadOnlyList<string> Fields { get; } =
        ["booking_date", "value_date", "amount", "debit", "credit", "fee", "description", "reference", "qr_reference", "counterpart_name", "counterpart_iban", "entry_reference"];
}
