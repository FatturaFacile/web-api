// <copyright file="CustomsTariffGridDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>A tariff grid. The rates are filled when one grid is shown.</summary>
public sealed record CustomsTariffGridDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type of service.</summary>
    public string ServiceType { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the grid is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when the grid was created.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the rates.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsTariffRateDto>? Rates { get; init; }
}
