// <copyright file="SamlServiceProviderUrls.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// The public SAML endpoints of this service for one tenant (the service provider side).
/// </summary>
/// <param name="EntityId">The service provider entity identifier (also its metadata URL).</param>
/// <param name="AcsUrl">The assertion consumer service URL.</param>
/// <param name="SloUrl">The single logout URL.</param>
/// <param name="MetadataUrl">The metadata URL.</param>
public sealed record SamlServiceProviderUrls(string EntityId, string AcsUrl, string SloUrl, string MetadataUrl);
