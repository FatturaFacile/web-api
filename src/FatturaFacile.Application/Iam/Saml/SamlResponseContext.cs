// <copyright file="SamlResponseContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// What a validator needs to trust a SAML response.
/// </summary>
/// <param name="SamlResponse">The base64 response posted to the assertion consumer service.</param>
/// <param name="IdpEntityId">The expected issuer.</param>
/// <param name="IdpCertificates">The trusted signing certificates (base64 DER).</param>
/// <param name="Urls">The service provider endpoints (audience and destination checks).</param>
/// <param name="ExpectedRequestId">The identifier of the request this response must answer (InResponseTo).</param>
/// <param name="EmailAttribute">The attribute that carries the e-mail address; the NameID is used when null.</param>
/// <param name="NameAttribute">The attribute that carries the display name.</param>
/// <param name="RoleAttribute">The attribute that carries the roles.</param>
public sealed record SamlResponseContext(
    string SamlResponse,
    string IdpEntityId,
    IReadOnlyList<string> IdpCertificates,
    SamlServiceProviderUrls Urls,
    string ExpectedRequestId,
    string? EmailAttribute,
    string? NameAttribute,
    string? RoleAttribute);
