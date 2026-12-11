// <copyright file="ReturnsSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The return rules of a company (table "returns_settings", one row per company): how many days after the invoice a customer can
/// still return goods, the warranty window, the restocking fee, the advance replacement SLA and the B-stock devaluation defaults.
/// </summary>
public sealed class ReturnsSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default return window, in days.</summary>
    public const int DefaultWindowDays = 30;

    /// <summary>The default warranty window, in days.</summary>
    public const int DefaultWarrantyWindowDays = 730;

    /// <summary>The default restocking fee, in percent.</summary>
    public const decimal DefaultRestockingFee = 10m;

    /// <summary>The default advance replacement SLA, in days.</summary>
    public const int DefaultAdvanceReplacementSla = 15;

    /// <summary>The default devaluation of grade B goods, in percent.</summary>
    public const decimal DefaultDevaluationGradeB = 20m;

    /// <summary>The default devaluation of grade C goods, in percent.</summary>
    public const decimal DefaultDevaluationGradeC = 35m;

    /// <summary>The longest return window, in days.</summary>
    public const int MaxWindowDays = 3650;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the days after the date of the invoice (or order) a customer can still return goods.</summary>
    public int ReturnWindowDays { get; private set; } = DefaultWindowDays;

    /// <summary>Gets the warranty window, in days.</summary>
    public int WarrantyWindowDays { get; } = DefaultWarrantyWindowDays;

    /// <summary>Gets the default restocking fee, in percent.</summary>
    public decimal DefaultRestockingFeePercent { get; } = DefaultRestockingFee;

    /// <summary>Gets the advance replacement SLA, in days.</summary>
    public int AdvanceReplacementSlaDays { get; } = DefaultAdvanceReplacementSla;

    /// <summary>Gets the devaluation of grade B goods, in percent.</summary>
    public decimal OutletDevaluationGradeBPercent { get; } = DefaultDevaluationGradeB;

    /// <summary>Gets the devaluation of grade C goods, in percent.</summary>
    public decimal OutletDevaluationGradeCPercent { get; } = DefaultDevaluationGradeC;

    /// <summary>Gets the warehouse the outlet (B-stock) goods go to.</summary>
    public Guid? OutletWarehouseId { get; private set; }

    /// <summary>Gets a value indicating whether the default reason codes were created for the company.</summary>
    public bool ReasonCodesSeeded { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the return window.
    /// </summary>
    /// <param name="days">The days, from 0 to <see cref="MaxWindowDays"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The days are out of range.</exception>
    public void SetWindow(int days)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(days);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(days, MaxWindowDays);
        ReturnWindowDays = days;
    }

    /// <summary>
    /// Sets the warehouse the outlet (B-stock) goods go to.
    /// </summary>
    /// <param name="warehouseId">The warehouse, or <see langword="null"/> for none.</param>
    public void SetOutletWarehouse(Guid? warehouseId) => OutletWarehouseId = warehouseId;

    /// <summary>
    /// Records that the default reason codes were created.
    /// </summary>
    public void MarkReasonCodesSeeded() => ReasonCodesSeeded = true;
}
