// <copyright file="CustomsDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Customs.Quotes;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>A forwarding dossier. The related rows are filled when one dossier is shown.</summary>
public sealed record CustomsDossierDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string DossierNumber { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the customer contact.</summary>
    public Guid CustomerContactId { get; init; }

    /// <summary>Gets the groupage consolidation.</summary>
    public Guid? ConsolidationId { get; init; }

    /// <summary>Gets the type of service.</summary>
    public string ServiceType { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the country of origin.</summary>
    public string? OriginCountry { get; init; }

    /// <summary>Gets the country of destination.</summary>
    public string? DestinationCountry { get; init; }

    /// <summary>Gets the Incoterms code.</summary>
    public string? Incoterms { get; init; }

    /// <summary>Gets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; init; }

    /// <summary>Gets the volume in cubic metres.</summary>
    public decimal VolumeM3 { get; init; }

    /// <summary>Gets the number of packages.</summary>
    public int Packages { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when the dossier was opened.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the costs and revenues.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsDossierChargeDto>? Charges { get; init; }

    /// <summary>Gets the attached files.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsDossierDocumentDto>? Documents { get; init; }

    /// <summary>Gets the deliveries.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsDossierDeliveryDto>? Deliveries { get; init; }

    /// <summary>Gets the customs declarations of the dossier.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsDeclarationDto>? Declarations { get; init; }

    /// <summary>Gets the quotes of the dossier.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsQuoteDto>? Quotes { get; init; }
}
