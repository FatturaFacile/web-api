// <copyright file="ScimPrincipal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The tenant and token a SCIM request authenticated with.
/// </summary>
/// <param name="TokenId">The token identifier.</param>
/// <param name="TenantId">The tenant the token belongs to.</param>
public sealed record ScimPrincipal(Guid TokenId, Guid TenantId);
