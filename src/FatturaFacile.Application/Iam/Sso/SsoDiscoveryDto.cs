// <copyright file="SsoDiscoveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The single sign-on option offered to an e-mail domain.
/// </summary>
/// <param name="TenantId">The tenant that owns the provider (the value to send to the start endpoints).</param>
/// <param name="Protocol">"oidc" or "saml".</param>
/// <param name="Name">The display name of the provider.</param>
public sealed record SsoDiscoveryDto(Guid TenantId, string Protocol, string Name);
