// <copyright file="VatSettlementPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The locked calculation of a VAT period (table "vat_settlement_periods", Laravel "VatSettlementPeriod"): the jurisdiction, the
/// dates, the regime and a snapshot of the calculation of the period, kept as JSON. It is linked to the VAT settlement of the same
/// period when there is one.
/// </summary>
public sealed class VatSettlementPeriod : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the jurisdiction, the period type, the regime, the basis and the status.
    /// </summary>
    public const int CodeMaxLength = 30;

    /// <summary>
    /// The number of decimals of the payable amount.
    /// </summary>
    public const int AmountDecimals = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="VatSettlementPeriod"/> class as a draft.
    /// </summary>
    /// <param name="jurisdiction">The jurisdiction (the ISO country of the tenant).</param>
    /// <param name="periodType">The periodicity (monthly, quarterly or semiannual).</param>
    /// <param name="periodFrom">The first day of the period.</param>
    /// <param name="periodTo">The last day of the period.</param>
    /// <param name="regime">The regime the calculation used.</param>
    /// <param name="basis">The VAT basis (agreed or received), if the jurisdiction has one.</param>
    /// <param name="calculationJson">The snapshot of the calculation as JSON.</param>
    /// <param name="payableAmount">The amount to pay.</param>
    /// <param name="vatSettlementId">The VAT settlement of the same period, if any.</param>
    /// <exception cref="ArgumentException">The period type is unknown or the dates are reversed.</exception>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The identity and snapshot of a locked period, bound by name by the persistence mapping.")]
    public VatSettlementPeriod(
        string jurisdiction,
        string periodType,
        DateOnly periodFrom,
        DateOnly periodTo,
        string? regime,
        string? basis,
        string calculationJson,
        decimal payableAmount,
        Guid? vatSettlementId)
    {
        if (!VatPeriodicities.All.Contains(periodType, StringComparer.Ordinal))
        {
            throw new ArgumentException("The period type is not accepted.", nameof(periodType));
        }

        if (periodTo < periodFrom)
        {
            throw new ArgumentException("The period ends before it starts.", nameof(periodTo));
        }

        Jurisdiction = CatalogText.Required(jurisdiction, CodeMaxLength, nameof(jurisdiction)).ToUpperInvariant();
        PeriodType = periodType;
        PeriodFrom = periodFrom;
        PeriodTo = periodTo;
        Regime = CatalogText.Optional(regime, CodeMaxLength, nameof(regime));
        Basis = CatalogText.Optional(basis, CodeMaxLength, nameof(basis));
        CalculationJson = CatalogText.Required(calculationJson, int.MaxValue, nameof(calculationJson));
        PayableAmount = payableAmount;
        VatSettlementId = vatSettlementId;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the VAT settlement of the same period.
    /// </summary>
    public Guid? VatSettlementId { get; }

    /// <summary>
    /// Gets the jurisdiction.
    /// </summary>
    public string Jurisdiction { get; }

    /// <summary>
    /// Gets the periodicity.
    /// </summary>
    public string PeriodType { get; }

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly PeriodFrom { get; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodTo { get; }

    /// <summary>
    /// Gets the regime the calculation used.
    /// </summary>
    public string? Regime { get; }

    /// <summary>
    /// Gets the VAT basis (agreed or received).
    /// </summary>
    public string? Basis { get; }

    /// <summary>
    /// Gets the snapshot of the calculation as JSON.
    /// </summary>
    public string CalculationJson { get; }

    /// <summary>
    /// Gets the amount to pay.
    /// </summary>
    public decimal PayableAmount { get; }

    /// <summary>
    /// Gets the status (see <see cref="VatSettlementPeriodStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = VatSettlementPeriodStatuses.Draft;

    /// <summary>
    /// Gets the moment the period was locked.
    /// </summary>
    public DateTime? LockedAt { get; private set; }

    /// <summary>
    /// Gets the user who locked the period.
    /// </summary>
    public Guid? LockedBy { get; private set; }

    /// <summary>
    /// Gets the moment the period was filed.
    /// </summary>
    public DateTime? FiledAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Locks a draft period.
    /// </summary>
    /// <param name="at">The moment of the lock.</param>
    /// <param name="by">The user who locks.</param>
    /// <exception cref="InvalidOperationException">The period is not a draft.</exception>
    public void Lock(DateTime at, Guid? by)
    {
        if (!string.Equals(Status, VatSettlementPeriodStatuses.Draft, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a draft period can be locked.");
        }

        Status = VatSettlementPeriodStatuses.Locked;
        LockedAt = at;
        LockedBy = by;
    }

    /// <summary>
    /// Marks a locked period as filed.
    /// </summary>
    /// <param name="at">The moment of the filing.</param>
    /// <exception cref="InvalidOperationException">The period is not locked.</exception>
    public void MarkFiled(DateTime at)
    {
        if (!string.Equals(Status, VatSettlementPeriodStatuses.Locked, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a locked period can be filed.");
        }

        Status = VatSettlementPeriodStatuses.Filed;
        FiledAt = at;
    }
}
