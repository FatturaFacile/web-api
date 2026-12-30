// <copyright file="DesignedReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>A saved designed report.</summary>
public sealed record DesignedReportDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the dataset.</summary>
    public string Dataset { get; init; } = string.Empty;

    /// <summary>Gets the specification.</summary>
    public JsonElement? Spec { get; init; }

    /// <summary>Gets the pivot layout.</summary>
    public JsonElement? Pivot { get; init; }

    /// <summary>Gets the calculated measures.</summary>
    public JsonElement? CalculatedFields { get; init; }

    /// <summary>Gets the formatting rules.</summary>
    public JsonElement? ConditionalFormatting { get; init; }

    /// <summary>Gets the chart.</summary>
    public JsonElement? ChartConfig { get; init; }

    /// <summary>Gets who sees the report.</summary>
    public string Visibility { get; init; } = string.Empty;

    /// <summary>Gets the roles it is shared with.</summary>
    public IReadOnlyList<string> SharedRoleIds { get; init; } = [];

    /// <summary>Gets a value indicating whether the whole company sees it.</summary>
    public bool IsShared { get; init; }

    /// <summary>Gets the users it is shared with; only the owner gets them.</summary>
    public IReadOnlyList<Guid> SharedWith { get; init; } = [];

    /// <summary>Gets a value indicating whether the caller owns the report.</summary>
    public bool IsOwner { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it was changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
