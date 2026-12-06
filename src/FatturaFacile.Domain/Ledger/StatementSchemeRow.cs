// <copyright file="StatementSchemeRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A row of a statement scheme (table "gl_statement_scheme_rows", Laravel "Modules\GeneralLedger\Models\StatementSchemeRow"): a
/// heading, a row that adds up the accounts with some prefixes, or a subtotal of rows above it.
/// </summary>
public sealed class StatementSchemeRow : BaseEnterpriseEntity, ITenantEntity
{
    private static readonly JsonSerializerOptions StoredJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="StatementSchemeRow"/> class.
    /// </summary>
    /// <param name="schemeId">The scheme the row belongs to.</param>
    /// <param name="sortOrder">The position of the row in the scheme.</param>
    /// <param name="definition">What the row says about itself.</param>
    public StatementSchemeRow(Guid schemeId, int sortOrder, StatementRowDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        SchemeId = schemeId;
        SortOrder = sortOrder;
        Code = CatalogText.Required(definition.Code, StatementSchemeRules.RowCodeMaxLength, nameof(definition));
        Label = CatalogText.Required(definition.Label, StatementSchemeRules.LabelMaxLength, nameof(definition));
        RowType = StatementSchemeRules.RowTypes.Contains(definition.RowType, StringComparer.Ordinal)
            ? definition.RowType
            : throw new ArgumentException("The row type does not exist.", nameof(definition));
        Sign = definition.Sign is { } value && !StatementSchemeRules.IsSign(value)
            ? throw new ArgumentOutOfRangeException(nameof(definition), value, "The sign must be 1 or -1.")
            : definition.Sign ?? StatementSchemeRules.DefaultSign;
        AccountPrefixesJson = JsonSerializer.Serialize(definition.AccountPrefixes, StoredJson);
        FormulaJson = JsonSerializer.Serialize(definition.Formula, StoredJson);
    }

    private StatementSchemeRow()
    {
        Code = string.Empty;
        Label = string.Empty;
        RowType = string.Empty;
        AccountPrefixesJson = "[]";
        FormulaJson = "[]";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the scheme the row belongs to.
    /// </summary>
    public Guid SchemeId { get; }

    /// <summary>
    /// Gets the position of the row in the scheme.
    /// </summary>
    public int SortOrder { get; }

    /// <summary>
    /// Gets the code, unique in the scheme.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the label.
    /// </summary>
    public string Label { get; }

    /// <summary>
    /// Gets the row type: "heading", "accounts" or "subtotal".
    /// </summary>
    public string RowType { get; }

    /// <summary>
    /// Gets the sign applied to the amount of the row: 1 or -1.
    /// </summary>
    public int Sign { get; }

    /// <summary>
    /// Gets the stored account prefixes (column "account_prefixes").
    /// </summary>
    public string AccountPrefixesJson { get; }

    /// <summary>
    /// Gets the stored formula (column "formula").
    /// </summary>
    public string FormulaJson { get; }

    /// <summary>
    /// Gets the account prefixes of an "accounts" row.
    /// </summary>
    public IReadOnlyList<string> AccountPrefixes =>
        JsonSerializer.Deserialize<List<string>>(AccountPrefixesJson, StoredJson) ?? [];

    /// <summary>
    /// Gets the operands of a "subtotal" row.
    /// </summary>
    public IReadOnlyList<StatementFormulaOperand> Formula =>
        JsonSerializer.Deserialize<List<StatementFormulaOperand>>(FormulaJson, StoredJson) ?? [];

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
