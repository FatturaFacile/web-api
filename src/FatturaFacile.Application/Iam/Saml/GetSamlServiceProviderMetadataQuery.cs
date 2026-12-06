// <copyright file="GetSamlServiceProviderMetadataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Builds the SAML service provider metadata of a tenant that has a SAML provider.
/// </summary>
/// <param name="TenantId">The tenant.</param>
public sealed record GetSamlServiceProviderMetadataQuery(Guid TenantId) : IQuery<string>;
