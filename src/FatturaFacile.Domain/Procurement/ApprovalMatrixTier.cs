// <copyright file="ApprovalMatrixTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A level of an approval matrix (table "approval_matrix_tiers"): who approves the documents whose amount falls between the
/// thresholds. Below every threshold no approval is needed.
/// </summary>
public sealed class ApprovalMatrixTier : BaseEnterpriseEntity, ITenantEntity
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
    /// The maximum length of the approver value.
    /// </summary>
    public const int ApproverValueMaxLength = 255;

    /// <summary>
    /// The length of an ISO 4217 currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The approval type of the tiers written through the API: every approver of the level has to approve.
    /// </summary>
    public const string AndParallel = "and_parallel";

    /// <summary>
    /// The number of decimals of a threshold.
    /// </summary>
    public const int Scale = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovalMatrixTier"/> class.
    /// </summary>
    /// <param name="approvalMatrixId">The matrix.</param>
    /// <param name="tierLevel">The level (1 to 20).</param>
    /// <param name="approverType">The approver type (see <see cref="ApproverTypes"/>).</param>
    /// <param name="approverValue">The role or the user identifier.</param>
    /// <exception cref="ArgumentOutOfRangeException">The level or the approver type is out of range.</exception>
    public ApprovalMatrixTier(Guid approvalMatrixId, int tierLevel, string approverType, string approverValue)
    {
        if (approvalMatrixId == Guid.Empty)
        {
            throw new ArgumentException("The matrix is required.", nameof(approvalMatrixId));
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(tierLevel, MinLevel);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(tierLevel, MaxLevel);
        ApprovalMatrixId = approvalMatrixId;
        TierLevel = tierLevel;
        ApproverType = ApproverTypes.IsValid(approverType)
            ? approverType
            : throw new ArgumentOutOfRangeException(nameof(approverType), approverType, "Unknown approver type.");
        ApproverValue = CatalogText.Required(approverValue, ApproverValueMaxLength, nameof(approverValue));
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the matrix.
    /// </summary>
    public Guid ApprovalMatrixId { get; }

    /// <summary>
    /// Gets the level.
    /// </summary>
    public int TierLevel { get; }

    /// <summary>
    /// Gets the approver type (see <see cref="ApproverTypes"/>).
    /// </summary>
    public string ApproverType { get; }

    /// <summary>
    /// Gets the role or the user identifier.
    /// </summary>
    public string ApproverValue { get; }

    /// <summary>
    /// Gets the approval type (see <see cref="AndParallel"/>).
    /// </summary>
    public string ApprovalType { get; } = AndParallel;

    /// <summary>
    /// Gets the amount from which the level applies.
    /// </summary>
    public decimal? ThresholdMin { get; private set; }

    /// <summary>
    /// Gets the amount up to which the level applies.
    /// </summary>
    public decimal? ThresholdMax { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the lower threshold belongs to the level.
    /// </summary>
    public bool ThresholdMinInclusive { get; } = true;

    /// <summary>
    /// Gets the currency of the thresholds.
    /// </summary>
    public string? Currency { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the amount range of the level.
    /// </summary>
    /// <param name="thresholdMin">The lower threshold (zero or more), or <see langword="null"/>.</param>
    /// <param name="thresholdMax">The upper threshold (zero or more), or <see langword="null"/>.</param>
    /// <param name="currency">The ISO 4217 currency of the thresholds, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">A threshold is negative or the currency is not three characters.</exception>
    public void SetThresholds(decimal? thresholdMin, decimal? thresholdMax, string? currency)
    {
        if (thresholdMin is < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(thresholdMin), thresholdMin, "A threshold cannot be negative.");
        }

        if (thresholdMax is < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(thresholdMax), thresholdMax, "A threshold cannot be negative.");
        }

        var code = CatalogText.Optional(currency, CurrencyLength, nameof(currency))?.ToUpperInvariant();
        if (code is { Length: not CurrencyLength })
        {
            throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must be three characters.");
        }

        ThresholdMin = thresholdMin is { } min ? decimal.Round(min, Scale, MidpointRounding.AwayFromZero) : null;
        ThresholdMax = thresholdMax is { } max ? decimal.Round(max, Scale, MidpointRounding.AwayFromZero) : null;
        Currency = code;
    }
}
