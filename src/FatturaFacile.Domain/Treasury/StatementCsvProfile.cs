// <copyright file="StatementCsvProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A saved column and delimiter mapping of the CSV statement export of a bank, table "statement_csv_profiles" (Laravel
/// "StatementCsvProfile").
/// </summary>
public sealed class StatementCsvProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest date format.</summary>
    public const int DateFormatMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="StatementCsvProfile"/> class.
    /// </summary>
    /// <param name="name">The name, unique in the tenant.</param>
    /// <param name="currency">The currency of the statements.</param>
    /// <param name="delimiter">The column delimiter (one character).</param>
    /// <param name="hasHeader">Whether the first row names the columns.</param>
    /// <param name="dateFormat">The format of the dates (a PHP style pattern such as "d/m/Y").</param>
    /// <param name="decimalSeparator">The decimal separator (one character).</param>
    /// <param name="thousandsSeparator">The thousands separator, if any.</param>
    /// <param name="accountIban">The IBAN of the account the statements belong to, if fixed.</param>
    /// <param name="columnsJson">The mapping of the fields to the columns, as a JSON object.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public StatementCsvProfile(string name, string currency, string delimiter, bool hasHeader, string dateFormat, string decimalSeparator, string? thousandsSeparator, string? accountIban, string columnsJson)
    {
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        Delimiter = delimiter;
        HasHeader = hasHeader;
        DateFormat = CatalogText.Required(dateFormat, DateFormatMaxLength, nameof(dateFormat));
        DecimalSeparator = decimalSeparator;
        ThousandsSeparator = thousandsSeparator;
        AccountIban = CatalogText.Optional(accountIban, 34, nameof(accountIban));
        ColumnsJson = columnsJson;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StatementCsvProfile"/> class for the persistence layer.
    /// </summary>
    private StatementCsvProfile()
    {
        Name = string.Empty;
        Currency = string.Empty;
        Delimiter = string.Empty;
        DateFormat = string.Empty;
        DecimalSeparator = string.Empty;
        ColumnsJson = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the column delimiter.</summary>
    public string Delimiter { get; }

    /// <summary>Gets a value indicating whether the first row names the columns.</summary>
    public bool HasHeader { get; }

    /// <summary>Gets the format of the dates.</summary>
    public string DateFormat { get; }

    /// <summary>Gets the decimal separator.</summary>
    public string DecimalSeparator { get; }

    /// <summary>Gets the thousands separator, if any.</summary>
    public string? ThousandsSeparator { get; }

    /// <summary>Gets the IBAN of the account, if fixed.</summary>
    public string? AccountIban { get; }

    /// <summary>Gets the mapping of the fields to the columns, as a JSON object.</summary>
    public string ColumnsJson { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
