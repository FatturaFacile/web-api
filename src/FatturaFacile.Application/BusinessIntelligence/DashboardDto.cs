// <copyright file="DashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A dashboard as one caller sees it.</summary>
public sealed record DashboardDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid OwnerId { get; init; }

    /// <summary>Gets the name of the owner.</summary>
    public string? OwnerName { get; init; }

    /// <summary>Gets a value indicating whether the caller owns it.</summary>
    public bool IsOwner { get; init; }

    /// <summary>Gets a value indicating whether the caller can change it.</summary>
    public bool CanEdit { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets who can open it.</summary>
    public string Visibility { get; init; } = string.Empty;

    /// <summary>Gets the period and dimension filters.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string Filters { get; init; } = "{}";

    /// <summary>Gets the widgets, from the top left.</summary>
    public IReadOnlyList<WidgetDto> Widgets { get; init; } = [];

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it was changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
