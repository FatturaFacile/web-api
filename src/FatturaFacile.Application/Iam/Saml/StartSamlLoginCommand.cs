// <copyright file="StartSamlLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Starts a SAML sign-in for a tenant and answers the identity provider redirect URL.
/// </summary>
/// <param name="TenantId">The tenant that owns the provider.</param>
public sealed record StartSamlLoginCommand(Guid? TenantId) : ICommand<SamlStartDto>;
