// <copyright file="ScimPrincipal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The tenant and token a SCIM request authenticated with.
/// </summary>
/// <param name="TokenId">The token identifier.</param>
/// <param name="TenantId">The tenant the token belongs to.</param>
/// <param name="IsTenantActive">Whether the organization is active; a request of an inactive one is refused (HTTP 403).</param>
public sealed record ScimPrincipal(Guid TokenId, Guid TenantId, bool IsTenantActive);
