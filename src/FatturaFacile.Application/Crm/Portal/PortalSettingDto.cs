// <copyright file="PortalSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Portal;

/// <summary>
/// The customer portal settings of the active tenant. A tenant without saved settings gets the defaults with a null
/// identifier.
/// </summary>
/// <param name="Id">The identifier; null until the settings are saved.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="PortalSlug">The portal slug.</param>
/// <param name="CustomDomain">The custom domain.</param>
/// <param name="LogoUrl">The logo URL.</param>
/// <param name="FaviconUrl">The favicon URL.</param>
/// <param name="PrimaryColor">The primary color.</param>
/// <param name="SecondaryColor">The secondary color.</param>
/// <param name="SupportEmail">The support e-mail address.</param>
/// <param name="PrivacyPolicyUrl">The privacy policy URL.</param>
/// <param name="RequireOtp">Whether the portal asks for a one-time password.</param>
/// <param name="AllowPartialPayments">Whether partial payments are allowed.</param>
/// <param name="CreatedAt">When the settings were created.</param>
/// <param name="UpdatedAt">When the settings were last updated.</param>
public sealed record PortalSettingDto(
    Guid? Id,
    Guid? TenantId,
    string? PortalSlug,
    string? CustomDomain,
    string? LogoUrl,
    string? FaviconUrl,
    string? PrimaryColor,
    string? SecondaryColor,
    string? SupportEmail,
    string? PrivacyPolicyUrl,
    bool RequireOtp,
    bool AllowPartialPayments,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
