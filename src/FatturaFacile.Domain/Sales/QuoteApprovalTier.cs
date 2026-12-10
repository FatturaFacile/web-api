// <copyright file="QuoteApprovalTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// One step of the approval ladder of a company (Laravel "QuoteApprovalTier", table "quote_approval_tiers"): a quote that
/// breaches the discount or margin limits of a tier needs the approval of the approver role of that tier and of every tier below.
/// </summary>
/// <param name="level">The level of the tier, unique among the active tiers of the tenant.</param>
/// <param name="name">The name.</param>
/// <param name="approverRole">The tenant role that decides this level.</param>
public sealed class QuoteApprovalTier(int level, string name, string approverRole) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The lowest level.
    /// </summary>
    public const int MinLevel = 1;

    /// <summary>
    /// The highest level.
    /// </summary>
    public const int MaxLevel = 20;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The maximum length of the approver role.
    /// </summary>
    public const int RoleMaxLength = 50;

    /// <summary>
    /// The lowest margin percentage a limit may state.
    /// </summary>
    public const decimal MinMarginLimit = -100m;

    /// <summary>
    /// The highest percentage a limit may state.
    /// </summary>
    public const decimal MaxPercentLimit = 100m;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the level of the tier.
    /// </summary>
    public int Level { get; private set; } = CheckLevel(level);

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the tenant role that decides this level.
    /// </summary>
    public string ApproverRole { get; private set; } = CatalogText.Required(approverRole, RoleMaxLength, nameof(approverRole));

    /// <summary>
    /// Gets the highest line discount percentage allowed without this level, if limited.
    /// </summary>
    public decimal? MaxLineDiscountPercent { get; private set; }

    /// <summary>
    /// Gets the highest global discount percentage allowed without this level, if limited.
    /// </summary>
    public decimal? MaxGlobalDiscountPercent { get; private set; }

    /// <summary>
    /// Gets the lowest gross margin percentage allowed without this level, if limited.
    /// </summary>
    public decimal? MinMarginPercent { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the tier takes part in the evaluation.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Assigns the owning tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the level, the name and the approver role.
    /// </summary>
    /// <param name="newLevel">The level.</param>
    /// <param name="newName">The name.</param>
    /// <param name="newApproverRole">The approver role.</param>
    public void Describe(int newLevel, string newName, string newApproverRole)
    {
        Level = CheckLevel(newLevel);
        Name = CatalogText.Required(newName, NameMaxLength, nameof(newName));
        ApproverRole = CatalogText.Required(newApproverRole, RoleMaxLength, nameof(newApproverRole));
    }

    /// <summary>
    /// Sets the limits of the tier.
    /// </summary>
    /// <param name="maxLineDiscountPercent">The highest line discount, or null for no limit.</param>
    /// <param name="maxGlobalDiscountPercent">The highest global discount, or null for no limit.</param>
    /// <param name="minMarginPercent">The lowest margin, or null for no limit.</param>
    public void SetLimits(decimal? maxLineDiscountPercent, decimal? maxGlobalDiscountPercent, decimal? minMarginPercent)
    {
        MaxLineDiscountPercent = CheckPercent(maxLineDiscountPercent, 0m, nameof(maxLineDiscountPercent));
        MaxGlobalDiscountPercent = CheckPercent(maxGlobalDiscountPercent, 0m, nameof(maxGlobalDiscountPercent));
        MinMarginPercent = CheckPercent(minMarginPercent, MinMarginLimit, nameof(minMarginPercent));
    }

    /// <summary>
    /// Activates or deactivates the tier.
    /// </summary>
    /// <param name="active">Whether the tier is active.</param>
    public void SetActive(bool active) => IsActive = active;

    private static int CheckLevel(int value) =>
        value is >= MinLevel and <= MaxLevel
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), value, "The level must be between 1 and 20.");

    private static decimal? CheckPercent(decimal? value, decimal minimum, string parameterName) =>
        value is { } number && (number < minimum || number > MaxPercentLimit)
            ? throw new ArgumentOutOfRangeException(parameterName, value, "The limit is outside the allowed percentage range.")
            : value;
}
