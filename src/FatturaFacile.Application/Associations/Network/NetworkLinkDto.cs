// <copyright file="NetworkLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>An affiliation and the consent given to it.</summary>
/// <param name="Id">The affiliation.</param>
/// <param name="ParentTenantId">The parent body.</param>
/// <param name="Parent">The name of the parent body, on a list.</param>
/// <param name="Status">The status.</param>
/// <param name="RequestedAt">When the parent asked.</param>
/// <param name="ConsentGrantedAt">When the consent was given.</param>
/// <param name="ConsentWithdrawnAt">When the consent was withdrawn.</param>
public sealed record NetworkLinkDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("parent_tenant_id")] Guid ParentTenantId,
    [property: JsonPropertyName("parent")] NetworkParentDto? Parent,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("requested_at")] DateTime RequestedAt,
    [property: JsonPropertyName("consent_granted_at")] DateTime? ConsentGrantedAt,
    [property: JsonPropertyName("consent_withdrawn_at")] DateTime? ConsentWithdrawnAt)
{
    /// <summary>Shapes an affiliation.</summary>
    /// <param name="link">The affiliation.</param>
    /// <param name="parent">The parent body, when loaded.</param>
    /// <returns>The shaped record.</returns>
    public static NetworkLinkDto From(AssociationNetworkLink link, NetworkParentDto? parent = null)
    {
        ArgumentNullException.ThrowIfNull(link);
        return new NetworkLinkDto(link.Id, link.ParentTenantId, parent, link.Status, link.RequestedAt, link.ConsentGrantedAt, link.ConsentWithdrawnAt);
    }
}
