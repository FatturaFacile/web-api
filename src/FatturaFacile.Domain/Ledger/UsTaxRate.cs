// <copyright file="UsTaxRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A sales tax rate of a jurisdiction for a period (table "us_tax_rates", Laravel "UsTaxRate"): the rate in percent, the days it
/// is in force and whether it also applies to the shipping charge.
/// </summary>
public sealed class UsTaxRate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The highest rate in percent.
    /// </summary>
    public const decimal MaxRatePercent = 25m;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsTaxRate"/> class.
    /// </summary>
    /// <param name="jurisdictionId">The jurisdiction the rate belongs to.</param>
    /// <param name="ratePercent">The rate in percent, between 0 and 25.</param>
    /// <param name="effectiveFrom">The first day the rate is in force.</param>
    /// <param name="effectiveTo">The last day the rate is in force, or <see langword="null"/> while it is open.</param>
    /// <param name="appliesToShipping">Whether the rate applies to the shipping charge.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is out of range or the period ends before it starts.</exception>
    public UsTaxRate(Guid jurisdictionId, decimal ratePercent, DateOnly effectiveFrom, DateOnly? effectiveTo, bool appliesToShipping)
    {
        JurisdictionId = jurisdictionId;
        Revise(ratePercent, effectiveFrom, effectiveTo, appliesToShipping);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the jurisdiction the rate belongs to.
    /// </summary>
    public Guid JurisdictionId { get; }

    /// <summary>
    /// Gets the rate in percent.
    /// </summary>
    public decimal RatePercent { get; private set; }

    /// <summary>
    /// Gets the first day the rate is in force.
    /// </summary>
    public DateOnly EffectiveFrom { get; private set; }

    /// <summary>
    /// Gets the last day the rate is in force; <see langword="null"/> while it is open.
    /// </summary>
    public DateOnly? EffectiveTo { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the rate applies to the shipping charge.
    /// </summary>
    public bool AppliesToShipping { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the figures of the rate.
    /// </summary>
    /// <param name="ratePercent">The rate in percent, between 0 and 25.</param>
    /// <param name="effectiveFrom">The first day the rate is in force.</param>
    /// <param name="effectiveTo">The last day the rate is in force, or <see langword="null"/> while it is open.</param>
    /// <param name="appliesToShipping">Whether the rate applies to the shipping charge.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is out of range or the period ends before it starts.</exception>
    public void Revise(decimal ratePercent, DateOnly effectiveFrom, DateOnly? effectiveTo, bool appliesToShipping)
    {
        if (ratePercent is < 0m or > MaxRatePercent)
        {
            throw new ArgumentOutOfRangeException(nameof(ratePercent), ratePercent, "The rate must be between 0 and 25.");
        }

        if (effectiveTo is { } end && end < effectiveFrom)
        {
            throw new ArgumentOutOfRangeException(nameof(effectiveTo), effectiveTo, "The period cannot end before it starts.");
        }

        RatePercent = ratePercent;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        AppliesToShipping = appliesToShipping;
    }

    /// <summary>
    /// Determines whether the rate is in force on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the day is inside the period.</returns>
    public bool IsEffectiveOn(DateOnly day) => EffectiveFrom <= day && (EffectiveTo is null || EffectiveTo >= day);
}
