// <copyright file="CustomsConsolidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Customs.Dossiers;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>A consolidation (groupage).</summary>
public sealed record CustomsConsolidationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reference.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the carrier.</summary>
    public string? CarrierName { get; init; }

    /// <summary>Gets the day of departure.</summary>
    public DateOnly? DepartureOn { get; init; }

    /// <summary>Gets the freight.</summary>
    public decimal FreightCost { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets when the freight was shared out.</summary>
    public DateTime? AllocatedAt { get; init; }

    /// <summary>Gets when the consolidation was made.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the dossiers, in the list.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsDossierDto>? Dossiers { get; init; }
}
