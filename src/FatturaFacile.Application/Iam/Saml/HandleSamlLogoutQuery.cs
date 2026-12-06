// <copyright file="HandleSamlLogoutQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Acknowledges a single logout call of the identity provider for a tenant that has a SAML provider (404 otherwise).
/// </summary>
/// <param name="TenantId">The tenant.</param>
public sealed record HandleSamlLogoutQuery(Guid TenantId) : IQuery<bool>;
