// <copyright file="ScimGroupMappingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// A mapping from an identity provider group to a tenant role.
/// </summary>
/// <param name="Id">The mapping identifier.</param>
/// <param name="GroupName">The group name in the identity provider.</param>
/// <param name="Role">The tenant role the members of the group receive.</param>
/// <param name="MemberCount">The number of tenant members holding the role.</param>
/// <param name="CreatedAt">When the mapping was created (UTC).</param>
/// <param name="UpdatedAt">When the mapping was last changed (UTC).</param>
public sealed record ScimGroupMappingDto(Guid Id, string GroupName, string Role, int? MemberCount, DateTime? CreatedAt, DateTime? UpdatedAt)
{
    /// <summary>
    /// Builds the DTO of a mapping.
    /// </summary>
    /// <param name="mapping">The mapping.</param>
    /// <param name="memberCount">The members holding the role.</param>
    /// <returns>The DTO.</returns>
    public static ScimGroupMappingDto From(ScimGroupMapping mapping, int? memberCount)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        return new ScimGroupMappingDto(mapping.Id, mapping.GroupName, mapping.Role, memberCount, mapping.CreatedAt, mapping.UpdatedAt);
    }
}
