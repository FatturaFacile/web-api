// <copyright file="SwissVatInputTaxAdjustment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// An input tax adjustment of the Swiss VAT return (Laravel "SwissVatInputTaxAdjustment", table
/// "swiss_vat_input_tax_adjustments"): a correction of the input tax for private use, mixed use, subsidies or the subsequent
/// deduction. It is a draft until it is approved; an approved adjustment is frozen.
/// </summary>
public sealed class SwissVatInputTaxAdjustment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The maximum length of the reference document.
    /// </summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The largest number of years elapsed.
    /// </summary>
    public const int MaxYearsElapsed = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatInputTaxAdjustment"/> class.
    /// </summary>
    /// <param name="values">The fields of the adjustment.</param>
    public SwissVatInputTaxAdjustment(InputTaxAdjustmentValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        Apply(values);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatInputTaxAdjustment"/> class for the persistence layer.
    /// </summary>
    private SwissVatInputTaxAdjustment()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the Swiss VAT return the adjustment is reported in, or <see langword="null"/> while it is not part of a return.
    /// </summary>
    public Guid? SwissVatReturnId { get; private set; }

    /// <summary>
    /// Gets the adjustment type.
    /// </summary>
    public string AdjustmentType { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the box of the VAT form the adjustment is reported in.
    /// </summary>
    public string AfcBox { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the day the adjustment takes effect.
    /// </summary>
    public DateOnly EffectiveDate { get; private set; }

    /// <summary>
    /// Gets the fiscal year (the year of the effective date).
    /// </summary>
    public int FiscalYear { get; private set; }

    /// <summary>
    /// Gets the asset category.
    /// </summary>
    public string? AssetCategory { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the reference document.
    /// </summary>
    public string? ReferenceDocument { get; private set; }

    /// <summary>
    /// Gets the original cost (CHF).
    /// </summary>
    public decimal? OriginalCostChf { get; private set; }

    /// <summary>
    /// Gets the VAT rate of the original purchase in percent.
    /// </summary>
    public decimal? OriginalVatRate { get; private set; }

    /// <summary>
    /// Gets the years elapsed since the purchase.
    /// </summary>
    public int? YearsElapsed { get; private set; }

    /// <summary>
    /// Gets the share of private or exempt use in percent.
    /// </summary>
    public decimal? PrivateOrExemptRatio { get; private set; }

    /// <summary>
    /// Gets the adjustment of the input tax (CHF).
    /// </summary>
    public decimal AdjustmentAmountChf { get; private set; }

    /// <summary>
    /// Gets the article of the VAT act the adjustment rests on.
    /// </summary>
    public string LegalBasis { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the status ("draft" or "approved").
    /// </summary>
    public string Status { get; private set; } = SwissVatVocabulary.StatusDraft;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the user who approved the adjustment.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the adjustment can still be changed or deleted.
    /// </summary>
    public bool IsDraft => string.Equals(Status, SwissVatVocabulary.StatusDraft, StringComparison.Ordinal);

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Reads the changeable fields as one value.
    /// </summary>
    /// <returns>The fields.</returns>
    public InputTaxAdjustmentValues ToValues() => new(
        AdjustmentType,
        EffectiveDate,
        AssetCategory,
        Description,
        ReferenceDocument,
        OriginalCostChf,
        OriginalVatRate,
        YearsElapsed,
        PrivateOrExemptRatio,
        AdjustmentAmountChf,
        Notes);

    /// <summary>
    /// Replaces the changeable fields of a draft.
    /// </summary>
    /// <param name="revised">The fields.</param>
    /// <exception cref="InvalidOperationException">The adjustment is approved.</exception>
    /// <exception cref="ArgumentException">A value is not valid.</exception>
    public void Revise(InputTaxAdjustmentValues revised)
    {
        if (!IsDraft)
        {
            throw new InvalidOperationException("An approved adjustment cannot be changed.");
        }

        ArgumentNullException.ThrowIfNull(revised);
        Apply(revised);
    }

    /// <summary>
    /// Approves the draft, which freezes it.
    /// </summary>
    /// <param name="approvedBy">The approving user, or <see langword="null"/> when unknown.</param>
    /// <exception cref="InvalidOperationException">The adjustment is already approved.</exception>
    public void Approve(Guid? approvedBy)
    {
        if (!IsDraft)
        {
            throw new InvalidOperationException("The adjustment is already approved.");
        }

        Status = SwissVatVocabulary.StatusApproved;
        ApprovedBy = approvedBy;
    }

    /// <summary>
    /// Reports the adjustment in a return, or takes it out of one.
    /// </summary>
    /// <param name="returnId">The return, or <see langword="null"/> to release the adjustment.</param>
    public void AttachToReturn(Guid? returnId) => SwissVatReturnId = returnId;

    /// <summary>
    /// Marks an approved adjustment as applied by the finalization of its return.
    /// </summary>
    /// <exception cref="InvalidOperationException">The adjustment is not approved.</exception>
    public void MarkApplied()
    {
        if (!string.Equals(Status, SwissVatVocabulary.StatusApproved, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only an approved adjustment can be applied.");
        }

        Status = SwissVatVocabulary.StatusApplied;
    }

    private static void Require(bool valid, string message, string parameterName)
    {
        if (!valid)
        {
            throw new ArgumentException(message, parameterName);
        }
    }

    private static InputTaxAdjustmentValues Validated(InputTaxAdjustmentValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        Require(SwissVatVocabulary.IsAdjustmentType(values.AdjustmentType), "The adjustment type is not supported.", nameof(values));
        Require(values.AssetCategory is null || SwissVatVocabulary.IsAssetCategory(values.AssetCategory), "The asset category is not supported.", nameof(values));
        Require(values.OriginalVatRate is null or (>= 0m and <= 100m), "The VAT rate must be between 0 and 100.", nameof(values));
        Require(values.PrivateOrExemptRatio is null or (>= 0m and <= 100m), "The ratio must be between 0 and 100.", nameof(values));
        Require(values.YearsElapsed is null or (>= 0 and <= MaxYearsElapsed), "The years elapsed must be between 0 and 30.", nameof(values));
        Require(values.AdjustmentAmountChf >= 0m && values.OriginalCostChf is null or >= 0m, "An amount cannot be negative.", nameof(values));
        return values;
    }

    private void Apply(InputTaxAdjustmentValues revised)
    {
        _ = Validated(revised);
        AdjustmentType = revised.AdjustmentType;
        AfcBox = SwissVatVocabulary.AfcBoxOf(revised.AdjustmentType);
        LegalBasis = SwissVatVocabulary.LegalBasisOf(revised.AdjustmentType);
        EffectiveDate = revised.EffectiveDate;
        FiscalYear = revised.EffectiveDate.Year;
        AssetCategory = revised.AssetCategory;
        Description = CatalogText.Required(revised.Description, DescriptionMaxLength, nameof(revised));
        ReferenceDocument = CatalogText.Optional(revised.ReferenceDocument, ReferenceMaxLength, nameof(revised));
        OriginalCostChf = revised.OriginalCostChf;
        OriginalVatRate = revised.OriginalVatRate;
        YearsElapsed = revised.YearsElapsed;
        PrivateOrExemptRatio = revised.PrivateOrExemptRatio;
        AdjustmentAmountChf = Math.Round(revised.AdjustmentAmountChf, 2, MidpointRounding.AwayFromZero);
        Notes = CatalogText.Optional(revised.Notes, NotesMaxLength, nameof(revised));
    }
}
