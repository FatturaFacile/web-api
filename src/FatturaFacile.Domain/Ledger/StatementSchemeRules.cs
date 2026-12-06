// <copyright file="StatementSchemeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The limits and the vocabularies of the financial statement schemes (Laravel "StoreStatementSchemeRequest").
/// </summary>
public static class StatementSchemeRules
{
    /// <summary>
    /// The statement type of an income statement.
    /// </summary>
    public const string IncomeStatement = "income_statement";

    /// <summary>
    /// The statement type of a balance sheet.
    /// </summary>
    public const string BalanceSheet = "balance_sheet";

    /// <summary>
    /// The row type of a heading, a row without amount.
    /// </summary>
    public const string Heading = "heading";

    /// <summary>
    /// The row type of a row that adds up the accounts with the given prefixes.
    /// </summary>
    public const string Accounts = "accounts";

    /// <summary>
    /// The row type of a row that adds up rows above it.
    /// </summary>
    public const string Subtotal = "subtotal";

    /// <summary>
    /// The maximum length of the scheme name.
    /// </summary>
    public const int NameMaxLength = 190;

    /// <summary>
    /// The maximum length of the scheme description.
    /// </summary>
    public const int DescriptionMaxLength = 5000;

    /// <summary>
    /// The maximum number of rows of a scheme.
    /// </summary>
    public const int MaxRows = 500;

    /// <summary>
    /// The maximum length of a row code and of the row code of a formula operand.
    /// </summary>
    public const int RowCodeMaxLength = 40;

    /// <summary>
    /// The maximum length of a row label.
    /// </summary>
    public const int LabelMaxLength = 255;

    /// <summary>
    /// The maximum length of an account prefix.
    /// </summary>
    public const int PrefixMaxLength = 50;

    /// <summary>
    /// The sign of a row that does not state one.
    /// </summary>
    public const int DefaultSign = 1;

    /// <summary>
    /// Gets the accepted statement types.
    /// </summary>
    public static IReadOnlyList<string> StatementTypes { get; } = [IncomeStatement, BalanceSheet];

    /// <summary>
    /// Gets the accepted row types.
    /// </summary>
    public static IReadOnlyList<string> RowTypes { get; } = [Heading, Accounts, Subtotal];

    /// <summary>
    /// Determines whether a sign is accepted (1 or -1).
    /// </summary>
    /// <param name="sign">The sign.</param>
    /// <returns><see langword="true"/> when the sign is 1 or -1.</returns>
    public static bool IsSign(int sign) => sign is 1 or -1;
}
