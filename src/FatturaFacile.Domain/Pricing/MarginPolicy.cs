// <copyright file="MarginPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// The minimum gross margin for a scope (table "margin_policies"): global, a category, a product or a price list.
/// </summary>
/// <param name="scope">The scope (see <see cref="MarginScopes"/>).</param>
/// <param name="minMarginPercent">The minimum margin in percent (-100 to 100).</param>
public sealed class MarginPolicy(string scope, decimal minMarginPercent) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the role that may approve an override.
    /// </summary>
    public const int RoleMaxLength = 40;

    /// <summary>
    /// The lowest margin a request may send.
    /// </summary>
    public const decimal MinPercent = -100m;

    /// <summary>
    /// The highest margin a request may send.
    /// </summary>
    public const decimal MaxPercent = 100m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the scope (see <see cref="MarginScopes"/>).
    /// </summary>
    public string Scope { get; private set; } = RequireScope(scope);

    /// <summary>
    /// Gets the scoped record (category, product or price list), empty for the global scope.
    /// </summary>
    public Guid? ScopeId { get; private set; }

    /// <summary>
    /// Gets the minimum margin in percent.
    /// </summary>
    public decimal MinMarginPercent { get; private set; } = RequirePercent(minMarginPercent);

    /// <summary>
    /// Gets the cost the margin is computed against (see <see cref="MarginCostBases"/>).
    /// </summary>
    public string CostBasis { get; private set; } = MarginCostBases.LastPurchaseCost;

    /// <summary>
    /// Gets a value indicating whether a document below the margin is blocked (otherwise it only warns).
    /// </summary>
    public bool BlockOnViolation { get; private set; } = true;

    /// <summary>
    /// Gets the role that may approve a below-margin document besides owners and administrators.
    /// </summary>
    public string? RequiresApprovalRole { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the scope and the scoped record.
    /// </summary>
    /// <param name="value">The scope.</param>
    /// <param name="scopeId">The scoped record, or <see langword="null"/>.</param>
    public void SetScope(string value, Guid? scopeId)
    {
        Scope = RequireScope(value);
        ScopeId = scopeId;
    }

    /// <summary>
    /// Sets the minimum margin.
    /// </summary>
    /// <param name="percent">The percentage (-100 to 100).</param>
    public void SetMinMargin(decimal percent) => MinMarginPercent = RequirePercent(percent);

    /// <summary>
    /// Sets how the policy is enforced.
    /// </summary>
    /// <param name="costBasis">The cost basis; a missing one restores the last purchase cost.</param>
    /// <param name="blockOnViolation">Whether a violation blocks the document.</param>
    /// <param name="approvalRole">The role that approves an override, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The cost basis is not supported.</exception>
    public void SetEnforcement(string? costBasis, bool blockOnViolation, string? approvalRole)
    {
        var basis = costBasis ?? MarginCostBases.LastPurchaseCost;
        if (!MarginCostBases.IsValid(basis))
        {
            throw new ArgumentOutOfRangeException(nameof(costBasis), costBasis, "Unknown cost basis.");
        }

        CostBasis = basis;
        BlockOnViolation = blockOnViolation;
        RequiresApprovalRole = CatalogText.Optional(approvalRole, RoleMaxLength, nameof(approvalRole));
    }

    private static string RequireScope(string value) =>
        MarginScopes.IsValid(value) ? value : throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown margin scope.");

    private static decimal RequirePercent(decimal value) =>
        value is >= MinPercent and <= MaxPercent ? value : throw new ArgumentOutOfRangeException(nameof(value), value, "The margin must be between -100 and 100.");
}
