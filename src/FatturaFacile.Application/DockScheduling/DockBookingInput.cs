// <copyright file="DockBookingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The fields of an appointment.</summary>
public sealed record DockBookingInput
{
    /// <summary>Gets the loading dock id.</summary>
    public Guid? LoadingDockId { get; init; }

    /// <summary>Gets the warehouse id.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the direction.</summary>
    public string? Direction { get; init; }

    /// <summary>Gets the scheduled start at.</summary>
    public DateTime? ScheduledStartAt { get; init; }

    /// <summary>Gets the reference type.</summary>
    public string? ReferenceType { get; init; }

    /// <summary>Gets the reference id.</summary>
    public Guid? ReferenceId { get; init; }

    /// <summary>Gets the reference number.</summary>
    public string? ReferenceNumber { get; init; }

    /// <summary>Gets the pallet count.</summary>
    public int? PalletCount { get; init; }

    /// <summary>Gets the parcel count.</summary>
    public int? ParcelCount { get; init; }

    /// <summary>Gets the cargo notes.</summary>
    public string? CargoNotes { get; init; }

    /// <summary>Gets a value indicating whether requires cold chain.</summary>
    public bool? RequiresColdChain { get; init; }

    /// <summary>Gets the special equipment needed.</summary>
    public IReadOnlyList<string>? SpecialEquipmentNeeded { get; init; }

    /// <summary>Gets the adr items.</summary>
    public IReadOnlyList<DockAdrItem>? AdrItems { get; init; }

    /// <summary>Gets the carrier company name.</summary>
    public string? CarrierCompanyName { get; init; }

    /// <summary>Gets the tractor plate.</summary>
    public string? TractorPlate { get; init; }

    /// <summary>Gets the trailer plate.</summary>
    public string? TrailerPlate { get; init; }

    /// <summary>Gets the driver name.</summary>
    public string? DriverName { get; init; }

    /// <summary>Gets the driver phone.</summary>
    public string? DriverPhone { get; init; }

    /// <summary>Gets the driver email.</summary>
    public string? DriverEmail { get; init; }

    /// <summary>Gets the driver language.</summary>
    public string? DriverLanguage { get; init; }

    /// <summary>Gets a value indicating whether send link.</summary>
    public bool? SendLink { get; init; }
}
