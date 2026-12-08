// <copyright file="InvoiceMatchToleranceRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A tolerance rule of the invoice matching (table "invoice_match_tolerance_rules"). A rule only carries what its scope needs: a
/// tenant rule has no supplier or category, a supplier rule no category, a category rule no supplier.
/// </summary>
public sealed class InvoiceMatchToleranceRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The default priority.
    /// </summary>
    public const int DefaultPriority = 100;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 120;

    /// <summary>
    /// The maximum length of the item category.
    /// </summary>
    public const int CategoryMaxLength = 60;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="InvoiceMatchToleranceRule"/> class.
    /// </summary>
    /// <param name="settings">The values of the rule.</param>
    public InvoiceMatchToleranceRule(ToleranceRuleSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        Apply(settings);
    }

    private InvoiceMatchToleranceRule()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the scope (see <see cref="ToleranceScopes"/>).
    /// </summary>
    public string Scope { get; private set; } = ToleranceScopes.Tenant;

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>
    /// Gets the item category.
    /// </summary>
    public string? ItemCategory { get; private set; }

    /// <summary>
    /// Gets the kind of matching the rule is limited to.
    /// </summary>
    public string? MatchType { get; private set; }

    /// <summary>
    /// Gets the priority: the lower wins inside a scope.
    /// </summary>
    public int Priority { get; private set; } = DefaultPriority;

    /// <summary>
    /// Gets the price tolerance in percent.
    /// </summary>
    public decimal PriceTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the price tolerance as an amount.
    /// </summary>
    public decimal PriceToleranceAmount { get; private set; }

    /// <summary>
    /// Gets the quantity tolerance in percent.
    /// </summary>
    public decimal QuantityTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the quantity tolerance as a quantity.
    /// </summary>
    public decimal QuantityToleranceAmount { get; private set; }

    /// <summary>
    /// Gets the currency the rule is limited to.
    /// </summary>
    public string? Currency { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the rule is applied.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the values of the rule.
    /// </summary>
    /// <param name="change">The new values.</param>
    public void Apply(ToleranceRuleSettings change)
    {
        ArgumentNullException.ThrowIfNull(change);
        Name = CatalogText.Required(change.Name, NameMaxLength, nameof(change));
        Scope = change.Scope;
        SupplierId = ToleranceScopes.UsesSupplier(change.Scope) ? change.SupplierId : null;
        ItemCategory = ToleranceScopes.UsesCategory(change.Scope)
            ? CatalogText.Optional(change.ItemCategory, CategoryMaxLength, nameof(change))
            : null;
        MatchType = change.MatchType;
        Priority = change.Priority;
        PriceTolerancePercent = change.PriceTolerancePercent;
        PriceToleranceAmount = change.PriceToleranceAmount;
        QuantityTolerancePercent = change.QuantityTolerancePercent;
        QuantityToleranceAmount = change.QuantityToleranceAmount;
        Currency = change.Currency?.ToUpperInvariant();
        IsActive = change.IsActive;
        Notes = CatalogText.Optional(change.Notes, NotesMaxLength, nameof(change));
    }
}
