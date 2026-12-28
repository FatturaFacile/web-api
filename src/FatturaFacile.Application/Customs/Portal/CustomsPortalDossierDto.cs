// <copyright file="CustomsPortalDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>What a customer sees of a shipment; costs and margins never leave the module.</summary>
public sealed record CustomsPortalDossierDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string DossierNumber { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the type of service.</summary>
    public string ServiceType { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the country of origin.</summary>
    public string? OriginCountry { get; init; }

    /// <summary>Gets the country of destination.</summary>
    public string? DestinationCountry { get; init; }

    /// <summary>Gets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; init; }

    /// <summary>Gets the volume in cubic metres.</summary>
    public decimal VolumeM3 { get; init; }

    /// <summary>Gets the number of packages.</summary>
    public int Packages { get; init; }

    /// <summary>Gets when the dossier was opened.</summary>
    public DateTime CreatedAt { get; init; }
}
