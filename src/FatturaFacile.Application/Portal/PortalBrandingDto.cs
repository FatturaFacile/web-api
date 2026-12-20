// <copyright file="PortalBrandingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Public white-label portal branding returned by GET /api/v1/portal/branding.
/// </summary>
/// <param name="CompanyName">The tenant company name.</param>
/// <param name="PortalSlug">The portal slug.</param>
/// <param name="LogoUrl">The logo URL.</param>
/// <param name="FaviconUrl">The favicon URL.</param>
/// <param name="PrimaryColor">The primary color.</param>
/// <param name="SecondaryColor">The secondary color.</param>
/// <param name="SupportEmail">The support email.</param>
/// <param name="PrivacyPolicyUrl">The privacy policy URL.</param>
/// <param name="Region">The tenant country/region code.</param>
public sealed record PortalBrandingDto(
    string? CompanyName,
    string? PortalSlug,
    string? LogoUrl,
    string? FaviconUrl,
    string? PrimaryColor,
    string? SecondaryColor,
    string? SupportEmail,
    string? PrivacyPolicyUrl,
    string? Region);
