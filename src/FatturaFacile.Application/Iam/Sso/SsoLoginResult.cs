// <copyright file="SsoLoginResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The account a completed single sign-on flow authenticated.
/// </summary>
/// <param name="UserId">The account.</param>
/// <param name="TenantId">The tenant of the provider.</param>
public sealed record SsoLoginResult(Guid UserId, Guid TenantId);
