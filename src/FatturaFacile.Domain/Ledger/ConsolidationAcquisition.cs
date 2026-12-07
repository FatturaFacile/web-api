// <copyright file="ConsolidationAcquisition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The acquisition of a member by the group (Laravel "ConsolidationAcquisition", table "gl_consolidation_acquisitions"): the cost, the
/// net assets at the date and the settings from which the goodwill is computed.
/// </summary>
/// <param name="groupId">The group.</param>
/// <param name="memberTenantId">The acquired member.</param>
/// <param name="acquisitionDate">The date of the acquisition.</param>
/// <param name="netAssetsAtAcquisition">The net assets of the member at the date.</param>
public sealed class ConsolidationAcquisition(Guid groupId, Guid memberTenantId, DateOnly acquisitionDate, decimal netAssetsAtAcquisition) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The number of decimals of the amounts and percentages.
    /// </summary>
    public const int Decimals = 4;

    /// <summary>
    /// The longest release of the provision, in years.
    /// </summary>
    public const int MaxReleaseYears = 100;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public Guid GroupId { get; } = groupId;

    /// <summary>
    /// Gets the acquired member.
    /// </summary>
    public Guid MemberTenantId { get; } = memberTenantId;

    /// <summary>
    /// Gets the date of the acquisition.
    /// </summary>
    public DateOnly AcquisitionDate { get; } = acquisitionDate;

    /// <summary>
    /// Gets the cost of the acquisition, if known.
    /// </summary>
    public decimal? Cost { get; private set; }

    /// <summary>
    /// Gets the net assets of the member at the date.
    /// </summary>
    public decimal NetAssetsAtAcquisition { get; } = netAssetsAtAcquisition;

    /// <summary>
    /// Gets the share that was acquired, in percent.
    /// </summary>
    public decimal? AcquiredPercentage { get; private set; }

    /// <summary>
    /// Gets a value indicating whether deferred taxes are recognised on the fair value adjustments.
    /// </summary>
    public bool RecogniseDeferredTax { get; private set; }

    /// <summary>
    /// Gets the rate of the deferred taxes, in percent.
    /// </summary>
    public decimal? DeferredTaxRate { get; private set; }

    /// <summary>
    /// Gets the currency the amounts were entered in, if not the group currency.
    /// </summary>
    public string? InputCurrency { get; private set; }

    /// <summary>
    /// Gets the future charges that were provided for at the acquisition.
    /// </summary>
    public decimal? ExpectedFutureCharges { get; private set; }

    /// <summary>
    /// Gets the years over which the provision for the future charges is released.
    /// </summary>
    public int? ProvisionReleaseYears { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the optional terms of the acquisition.
    /// </summary>
    /// <param name="cost">The cost, if known.</param>
    /// <param name="acquiredPercentage">The share acquired, above 0 and up to 100 percent, if known.</param>
    /// <param name="inputCurrency">The ISO 4217 code of the currency of the amounts, if not the group currency.</param>
    /// <param name="expectedFutureCharges">The future charges provided for, above 0, if any.</param>
    /// <param name="provisionReleaseYears">The years of the release of the provision, from 1 to 100, if any.</param>
    /// <exception cref="ArgumentOutOfRangeException">The share, the charges or the years are out of range.</exception>
    public void Describe(decimal? cost, decimal? acquiredPercentage, string? inputCurrency, decimal? expectedFutureCharges, int? provisionReleaseYears)
    {
        Cost = cost;
        AcquiredPercentage = acquiredPercentage is null or (> 0 and <= 100)
            ? acquiredPercentage
            : throw new ArgumentOutOfRangeException(nameof(acquiredPercentage), acquiredPercentage, "The share is above 0 and up to 100 percent.");
        InputCurrency = CatalogText.Optional(inputCurrency, ConsolidationGroup.CurrencyLength, nameof(inputCurrency))?.ToUpperInvariant();
        ExpectedFutureCharges = expectedFutureCharges is null or > 0
            ? expectedFutureCharges
            : throw new ArgumentOutOfRangeException(nameof(expectedFutureCharges), expectedFutureCharges, "The charges are above 0.");
        ProvisionReleaseYears = provisionReleaseYears is null or (>= 1 and <= MaxReleaseYears)
            ? provisionReleaseYears
            : throw new ArgumentOutOfRangeException(nameof(provisionReleaseYears), provisionReleaseYears, "The release is 1 to 100 years.");
    }

    /// <summary>
    /// Sets the deferred tax on the fair value adjustments.
    /// </summary>
    /// <param name="recognise">Whether deferred taxes are recognised.</param>
    /// <param name="rate">The rate in percent from 0 to 100, or <see langword="null"/> for none.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is not from 0 to 100.</exception>
    public void SetDeferredTax(bool recognise, decimal? rate)
    {
        RecogniseDeferredTax = recognise;
        DeferredTaxRate = rate is null or (>= 0 and <= 100)
            ? rate
            : throw new ArgumentOutOfRangeException(nameof(rate), rate, "The rate is 0 to 100 percent.");
    }
}
