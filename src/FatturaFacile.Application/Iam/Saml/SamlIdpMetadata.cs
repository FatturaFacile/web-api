// <copyright file="SamlIdpMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// The relevant content of the metadata document of a SAML identity provider.
/// </summary>
/// <param name="EntityId">The entity identifier.</param>
/// <param name="SsoUrl">The single sign-on URL (HTTP-Redirect binding preferred).</param>
/// <param name="SloUrl">The single logout URL, when published.</param>
/// <param name="Certificates">The signing certificates (base64 DER without armor).</param>
public sealed record SamlIdpMetadata(string EntityId, string SsoUrl, string? SloUrl, IReadOnlyList<string> Certificates);
