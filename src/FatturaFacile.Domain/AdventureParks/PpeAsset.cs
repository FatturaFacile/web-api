// <copyright file="PpeAsset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// One physical item of the personal protective equipment register (UNI EN 365) with its life and inspections.
/// The item decides whether it can be handed out on a day and blocks itself when its life or inspection runs out.
/// </summary>
public sealed class PpeAsset : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest serial code.</summary>
    public const int SerialCodeMaxLength = 60;

    /// <summary>Longest brand or model.</summary>
    public const int BrandMaxLength = 100;

    /// <summary>Longest batch number.</summary>
    public const int BatchNumberMaxLength = 60;

    /// <summary>Longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="PpeAsset"/> class.
    /// </summary>
    /// <param name="serialCode">The serial code.</param>
    /// <param name="category">The category.</param>
    /// <param name="manufacturerMaxLifespanDate">The last day of the manufacturer lifespan.</param>
    public PpeAsset(string serialCode, string category, DateOnly manufacturerMaxLifespanDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serialCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        SerialCode = serialCode;
        Category = category;
        ManufacturerMaxLifespanDate = manufacturerMaxLifespanDate;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the serial code, unique in the tenant.</summary>
    public string SerialCode { get; set; }

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; }

    /// <summary>Gets or sets the size.</summary>
    public string Size { get; set; } = PpeSizes.Universal;

    /// <summary>Gets or sets the smallest height that fits.</summary>
    public int? MinHeightCm { get; set; }

    /// <summary>Gets or sets the largest height that fits.</summary>
    public int? MaxHeightCm { get; set; }

    /// <summary>Gets or sets the smallest weight that fits.</summary>
    public int? MinWeightKg { get; set; }

    /// <summary>Gets or sets the largest weight that fits.</summary>
    public int? MaxWeightKg { get; set; }

    /// <summary>Gets or sets the brand.</summary>
    public string? Brand { get; set; }

    /// <summary>Gets or sets the model.</summary>
    public string? Model { get; set; }

    /// <summary>Gets or sets the batch number.</summary>
    public string? BatchNumber { get; set; }

    /// <summary>Gets or sets the purchase date.</summary>
    public DateOnly? PurchaseDate { get; set; }

    /// <summary>Gets or sets the day of the first use.</summary>
    public DateOnly? FirstUseDate { get; set; }

    /// <summary>Gets or sets the last day of the manufacturer lifespan.</summary>
    public DateOnly ManufacturerMaxLifespanDate { get; set; }

    /// <summary>Gets or sets how many times the item has been rented.</summary>
    public int RentalCycleCount { get; set; }

    /// <summary>Gets or sets the hours of use.</summary>
    public decimal CumulativeUsageHours { get; set; }

    /// <summary>Gets or sets the day of the last inspection.</summary>
    public DateOnly? LastInspectionDate { get; set; }

    /// <summary>Gets or sets the day the next inspection is due.</summary>
    public DateOnly? NextInspectionDueDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PpeStatuses.Available;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Tells whether the manufacturer lifespan has run out.</summary>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> after the last day of the lifespan.</returns>
    public bool IsLifespanExpiredOn(DateOnly date) => date > ManufacturerMaxLifespanDate;

    /// <summary>Tells whether the annual inspection is overdue.</summary>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> after the due date.</returns>
    public bool IsInspectionOverdueOn(DateOnly date) => date > NextInspectionDueDate;

    /// <summary>Gets why the item cannot be handed out.</summary>
    /// <param name="date">The day.</param>
    /// <returns>One of <see cref="PpeBlockReasons"/>, or <see langword="null"/> when it can be assigned.</returns>
    public string? BlockedReason(DateOnly date)
    {
        if (IsLifespanExpiredOn(date))
        {
            return PpeBlockReasons.LifespanExpired;
        }

        var statusReason = HasStatus(PpeStatuses.Available) ? null : PpeBlockReasons.Status;
        return IsInspectionOverdueOn(date) ? PpeBlockReasons.InspectionOverdue : statusReason;
    }

    /// <summary>
    /// Tells whether the item counts in the stock of a day: it is in the park (available or out with a visitor) and its life and
    /// inspection are valid that day. A harness that is out with a visitor is booked by that ticket, not missing.
    /// </summary>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> when it counts.</returns>
    public bool CountsAsStockOn(DateOnly date) =>
        (HasStatus(PpeStatuses.Available) || HasStatus(PpeStatuses.InUse)) && !IsLifespanExpiredOn(date) && !IsInspectionOverdueOn(date);

    /// <summary>Hands the item out; the blocking rules apply on the day of the hand-out.</summary>
    /// <param name="date">The day.</param>
    /// <exception cref="AdventureParksRuleException">The item is blocked.</exception>
    public void Assign(DateOnly date)
    {
        if (BlockedReason(date) is { } reason)
        {
            throw BlockedException(reason);
        }

        Status = PpeStatuses.InUse;
        FirstUseDate ??= date;
    }

    /// <summary>
    /// Takes the item back: one more rental cycle, the hours of use added up, and the item is available again unless its life
    /// or its inspection ran out in the meantime.
    /// </summary>
    /// <param name="usageHours">The hours of use.</param>
    /// <param name="date">The day.</param>
    public void Release(decimal usageHours, DateOnly date)
    {
        RentalCycleCount++;
        CumulativeUsageHours = Math.Round(CumulativeUsageHours + Math.Max(0m, usageHours), 2, MidpointRounding.AwayFromZero);
        if (HasStatus(PpeStatuses.InUse))
        {
            Status = PpeStatuses.Available;
            _ = SyncStatus(date);
        }
    }

    /// <summary>Builds the refusal to hand the item out.</summary>
    /// <param name="reason">One of <see cref="PpeBlockReasons"/>.</param>
    /// <returns>The exception.</returns>
    public AdventureParksRuleException BlockedException(string reason) =>
        new(
            "ppe_blocked",
            $"The PPE cannot be handed out: {reason}.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["serial_code"] = SerialCode,
                ["category"] = Category,
                ["reason"] = reason,
                ["status"] = Status,
            });

    /// <summary>Blocks an available or rented item whose lifespan or inspection ran out.</summary>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> when the status changed.</returns>
    public bool SyncStatus(DateOnly date)
    {
        if ((!HasStatus(PpeStatuses.Available) && !HasStatus(PpeStatuses.InUse)) || (!IsLifespanExpiredOn(date) && !IsInspectionOverdueOn(date)))
        {
            return false;
        }

        Status = PpeStatuses.ExpiredBlocked;
        return true;
    }

    /// <summary>
    /// Applies an inspection: a failed one sends the item to maintenance, a passed annual one unlocks it and moves the next due
    /// date. A pass never revives an item past the manufacturer lifespan or a decommissioned one.
    /// </summary>
    /// <param name="inspectionType">One of <see cref="InspectionTypes"/>.</param>
    /// <param name="outcome">One of <see cref="InspectionOutcomes"/>.</param>
    /// <param name="inspectedOn">The day of the inspection.</param>
    /// <param name="nextDue">The next due date, a year after the inspection when not stated.</param>
    public void ApplyInspection(string inspectionType, string outcome, DateOnly inspectedOn, DateOnly? nextDue)
    {
        LastInspectionDate = inspectedOn;

        if (string.Equals(outcome, InspectionOutcomes.Fail, StringComparison.Ordinal))
        {
            if (!HasStatus(PpeStatuses.Decommissioned))
            {
                Status = PpeStatuses.MaintenanceRequired;
            }

            return;
        }

        if (!string.Equals(inspectionType, InspectionTypes.AnnualEn365, StringComparison.Ordinal))
        {
            return;
        }

        NextInspectionDueDate = nextDue ?? inspectedOn.AddMonths(AdventureParksDefaults.AnnualInspectionMonths);

        if (HasStatus(PpeStatuses.MaintenanceRequired) || HasStatus(PpeStatuses.ExpiredBlocked))
        {
            Status = IsLifespanExpiredOn(inspectedOn) ? PpeStatuses.ExpiredBlocked : PpeStatuses.Available;
        }
    }

    /// <summary>Gets the days left of the lifespan, negative after its end.</summary>
    /// <param name="today">The day.</param>
    /// <returns>The days.</returns>
    public int LifespanRemainingDays(DateOnly today) => ManufacturerMaxLifespanDate.DayNumber - today.DayNumber;

    /// <summary>Gets the share of the life used, from the first use (or purchase) to the manufacturer limit.</summary>
    /// <param name="today">The day.</param>
    /// <returns>A value between 0 and 100 with one decimal.</returns>
    public decimal LifespanPercentUsed(DateOnly today)
    {
        if ((FirstUseDate ?? PurchaseDate) is not { } start)
        {
            return 0m;
        }

        var total = ManufacturerMaxLifespanDate.DayNumber - start.DayNumber;
        if (total <= 0)
        {
            return 100m;
        }

        var used = today.DayNumber - start.DayNumber;
        return Math.Round(Math.Clamp(used * 100m / total, 0m, 100m), 1, MidpointRounding.AwayFromZero);
    }

    private bool HasStatus(string status) => string.Equals(Status, status, StringComparison.Ordinal);
}
