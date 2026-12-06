// <copyright file="ScimGroupResource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// A provisioned group: an identity provider group mapped to a tenant role, with the members holding the role.
/// </summary>
/// <param name="Id">The mapping identifier.</param>
/// <param name="DisplayName">The group name.</param>
/// <param name="Role">The tenant role of the group.</param>
/// <param name="Members">The users holding the role.</param>
public sealed record ScimGroupResource(Guid Id, string DisplayName, string Role, IReadOnlyList<ScimUserResource> Members);
