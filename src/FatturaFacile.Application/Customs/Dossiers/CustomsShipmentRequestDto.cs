// <copyright file="CustomsShipmentRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>A shipment request of a customer.</summary>
public sealed record CustomsShipmentRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer contact.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the type of service.</summary>
    public string ServiceType { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the country of origin.</summary>
    public string OriginCountry { get; init; } = string.Empty;

    /// <summary>Gets the country of destination.</summary>
    public string DestinationCountry { get; init; } = string.Empty;

    /// <summary>Gets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; init; }

    /// <summary>Gets the volume in cubic metres.</summary>
    public decimal VolumeM3 { get; init; }

    /// <summary>Gets the number of packages.</summary>
    public int Packages { get; init; }

    /// <summary>Gets the day of the pick-up.</summary>
    public DateOnly? PickupOn { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the dossier the request became.</summary>
    public Guid? DossierId { get; init; }

    /// <summary>Gets when the request was sent.</summary>
    public DateTime CreatedAt { get; init; }
}
