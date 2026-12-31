// <copyright file="CarrierConfirmationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>What the carrier enters to confirm a slot.</summary>
public sealed record CarrierConfirmationInput
{
    /// <summary>Gets the slot start.</summary>
    public DateTime? SlotStart { get; init; }

    /// <summary>Gets the dock id.</summary>
    public Guid? DockId { get; init; }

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

    /// <summary>Gets the carrier company name.</summary>
    public string? CarrierCompanyName { get; init; }

    /// <summary>Gets the locale.</summary>
    public string? Locale { get; init; }
}
