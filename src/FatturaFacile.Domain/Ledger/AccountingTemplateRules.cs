// <copyright file="AccountingTemplateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The vocabulary and the limits of the accounting templates (Laravel "StoreAccountingTemplateRequest").
/// </summary>
public static partial class AccountingTemplateRules
{
    /// <summary>
    /// The debit side.
    /// </summary>
    public const string Debit = "debit";

    /// <summary>
    /// The credit side.
    /// </summary>
    public const string Credit = "credit";

    /// <summary>
    /// The net amount.
    /// </summary>
    public const string NetAmount = "amount";

    /// <summary>
    /// The tax amount.
    /// </summary>
    public const string TaxAmount = "tax";

    /// <summary>
    /// The gross amount (net plus tax).
    /// </summary>
    public const string GrossAmount = "gross";

    /// <summary>
    /// The parameter type of an account.
    /// </summary>
    public const string AccountParameter = "account";

    /// <summary>
    /// The parameter type of the amount.
    /// </summary>
    public const string AmountParameter = "amount";

    /// <summary>
    /// The parameter type of the tax rate.
    /// </summary>
    public const string RateParameter = "rate";

    /// <summary>
    /// The default category of a template.
    /// </summary>
    public const string DefaultCategory = "general";

    /// <summary>
    /// The default journal type of a template.
    /// </summary>
    public const string DefaultJournalType = "standard";

    /// <summary>
    /// The default ledger of a template.
    /// </summary>
    public const string DefaultLedgerType = "statutory";

    /// <summary>
    /// The maximum length of the template code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the category, the journal type and the ledger type columns.
    /// </summary>
    public const int ClassifierMaxLength = 30;

    /// <summary>
    /// The maximum length of a localized name and of a line description.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The maximum length of a localized description.
    /// </summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>
    /// The maximum length of a parameter key.
    /// </summary>
    public const int ParameterKeyMaxLength = 50;

    /// <summary>
    /// The maximum length of the account of a line.
    /// </summary>
    public const int LineAccountMaxLength = 60;

    /// <summary>
    /// The fewest lines a template needs.
    /// </summary>
    public const int MinLines = 2;

    /// <summary>
    /// Gets the categories.
    /// </summary>
    public static IReadOnlyList<string> Categories { get; } = [DefaultCategory, "payroll", "interest", "self_invoice", "advance", "expense", "revenue", "vat", "tax"];

    /// <summary>
    /// Gets the journal types.
    /// </summary>
    public static IReadOnlyList<string> JournalTypes { get; } = [DefaultJournalType, "adjusting"];

    /// <summary>
    /// Gets the ledgers.
    /// </summary>
    public static IReadOnlyList<string> LedgerTypes { get; } = [DefaultLedgerType, "tax", "ifrs"];

    /// <summary>
    /// Gets the parameter types.
    /// </summary>
    public static IReadOnlyList<string> ParameterTypes { get; } = [AccountParameter, AmountParameter, RateParameter];

    /// <summary>
    /// Gets the sides.
    /// </summary>
    public static IReadOnlyList<string> Sides { get; } = [Debit, Credit];

    /// <summary>
    /// Gets the amounts a line can carry.
    /// </summary>
    public static IReadOnlyList<string> AmountKinds { get; } = [NetAmount, TaxAmount, GrossAmount];

    /// <summary>
    /// Gets the locales a template must be named in.
    /// </summary>
    public static IReadOnlyList<string> NameLocales { get; } = ["it", "de", "fr", "en"];

    /// <summary>
    /// Gets the ledger books a template can be posted to (Laravel "LedgerBook::accepted").
    /// </summary>
    public static IReadOnlyList<string> LedgerBooks { get; } = ["01", "02", "03", "statutory", "tax", "ifrs"];

    /// <summary>
    /// Gets the most ledger books a posting can target.
    /// </summary>
    public static int MaxLedgerBooks => 3;

    [GeneratedRegex("^[A-Z0-9_\\-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }

    [GeneratedRegex("^[a-z][a-z0-9_]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex KeyPattern { get; }

    /// <summary>
    /// Determines whether a template code is well formed (capital letters, digits, underscore and hyphen).
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when the code is well formed.</returns>
    public static bool IsCode(string? code) => code is not null && CodePattern.IsMatch(code);

    /// <summary>
    /// Determines whether a parameter key is well formed (a lowercase letter, then lowercase letters, digits and underscores).
    /// </summary>
    /// <param name="key">The key.</param>
    /// <returns><see langword="true"/> when the key is well formed.</returns>
    public static bool IsParameterKey(string? key) => key is not null && KeyPattern.IsMatch(key);
}
