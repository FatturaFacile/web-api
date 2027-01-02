// <copyright file="CrmSegmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>A segment.</summary>
/// <param name="Id">The id.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Entity">Contacts or leads.</param>
/// <param name="Filters">The conditions.</param>
/// <param name="IsActive">Whether it is in use.</param>
/// <param name="MembersCount">The current members, when asked for.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record CrmSegmentDto(
    Guid Id,
    string Name,
    string? Description,
    string Entity,
    JsonElement Filters,
    bool IsActive,
    int? MembersCount,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>Builds the answer of a segment.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="membersCount">The current members.</param>
    /// <returns>The answer.</returns>
    public static CrmSegmentDto From(CrmSegment segment, int? membersCount = null)
    {
        ArgumentNullException.ThrowIfNull(segment);
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(segment.Filters) ? "[]" : segment.Filters);
        return new CrmSegmentDto(
            segment.Id,
            segment.Name,
            segment.Description,
            segment.Entity,
            document.RootElement.Clone(),
            segment.IsActive,
            membersCount,
            segment.CreatedAt,
            segment.UpdatedAt);
    }
}
