// <copyright file="RepairWarranty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// The warranty status of a serial number (the legacy "RepairOrderService::warrantyStatus"): the dates are the ones entered on the
/// serial number, no period is assumed.
/// </summary>
public static class RepairWarranty
{
    /// <summary>
    /// The status of a serial number without warranty end date.
    /// </summary>
    public const string None = "none";

    /// <summary>
    /// The status of a warranty that starts later.
    /// </summary>
    public const string NotStarted = "not_started";

    /// <summary>
    /// The status of a warranty that ended.
    /// </summary>
    public const string Expired = "expired";

    /// <summary>
    /// The status of a warranty that covers the day.
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// Computes the warranty status of a serial number on a day.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <param name="on">The day.</param>
    /// <returns>The status and the days left.</returns>
    public static WarrantyStatusDto StatusOf(StockSerialNumber serial, DateOnly on)
    {
        ArgumentNullException.ThrowIfNull(serial);
        return (serial.WarrantyStartDate, serial.WarrantyEndDate) switch
        {
            (_, null) => new WarrantyStatusDto(None, DaysLeft: null),
            ({ } start, _) when on < start => new WarrantyStatusDto(NotStarted, DaysLeft: null),
            (_, { } end) when on > end => new WarrantyStatusDto(Expired, DaysLeft: 0),
            (_, { } end) => new WarrantyStatusDto(Active, end.DayNumber - on.DayNumber),
        };
    }
}
