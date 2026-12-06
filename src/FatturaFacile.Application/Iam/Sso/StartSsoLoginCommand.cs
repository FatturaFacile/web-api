// <copyright file="StartSsoLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Starts an OpenID Connect sign-in for a tenant and answers the authorization URL of its provider.
/// </summary>
/// <param name="TenantId">The tenant that owns the provider.</param>
public sealed record StartSsoLoginCommand(Guid? TenantId) : ICommand<SsoStartDto>;
