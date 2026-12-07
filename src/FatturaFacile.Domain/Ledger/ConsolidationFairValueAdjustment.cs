// <copyright file="ConsolidationFairValueAdjustment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A fair value adjustment of an acquisition (Laravel "ConsolidationFairValueAdjustment", table "gl_consolidation_fair_value_adjustments"):
/// the amount by which an asset or a liability of the acquired member differs from its book value.
/// </summary>
/// <param name="acquisitionId">The acquisition.</param>
/// <param name="accountCode">The code of the adjusted account.</param>
/// <param name="accountName">The name of the adjusted account, if any.</param>
/// <param name="accountType">The kind of account, see <see cref="ConsolidationVocabulary.AdjustmentAccountTypes"/>.</param>
/// <param name="amount">The adjustment.</param>
/// <param name="usefulLifeYears">The years over which the adjustment is released, if any.</param>
public sealed class ConsolidationFairValueAdjustment(Guid acquisitionId, string accountCode, string? accountName, string accountType, decimal amount, int? usefulLifeYears) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the account name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The longest useful life, in years.
    /// </summary>
    public const int MaxUsefulLifeYears = 100;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the acquisition.
    /// </summary>
    public Guid AcquisitionId { get; } = acquisitionId;

    /// <summary>
    /// Gets the code of the adjusted account.
    /// </summary>
    public string AccountCode { get; } = CatalogText.Required(accountCode, ConsolidationGroup.CodeMaxLength, nameof(accountCode));

    /// <summary>
    /// Gets the name of the adjusted account.
    /// </summary>
    public string? AccountName { get; } = CatalogText.Optional(accountName, NameMaxLength, nameof(accountName));

    /// <summary>
    /// Gets the kind of account.
    /// </summary>
    public string AccountType { get; } = ConsolidationVocabulary.Require(ConsolidationVocabulary.AdjustmentAccountTypes, accountType, nameof(accountType));

    /// <summary>
    /// Gets the adjustment.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <summary>
    /// Gets the years over which the adjustment is released.
    /// </summary>
    public int? UsefulLifeYears { get; } = usefulLifeYears is null or (>= 1 and <= MaxUsefulLifeYears)
        ? usefulLifeYears
        : throw new ArgumentOutOfRangeException(nameof(usefulLifeYears), usefulLifeYears, "The useful life is 1 to 100 years.");

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
