// <copyright file="PortalSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// The customer portal settings of a tenant (table "portal_settings"): a single row per tenant holding the branding,
/// the public address and the portal behavior.
/// </summary>
public sealed class PortalSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the portal slug.
    /// </summary>
    public const int SlugMaxLength = 63;

    /// <summary>
    /// The maximum length of the custom domain.
    /// </summary>
    public const int DomainMaxLength = 253;

    /// <summary>
    /// The maximum length of a URL.
    /// </summary>
    public const int UrlMaxLength = 500;

    /// <summary>
    /// The maximum length of the support e-mail address.
    /// </summary>
    public const int EmailMaxLength = 254;

    /// <summary>
    /// The length of a "#rrggbb" color.
    /// </summary>
    public const int ColorLength = 7;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the portal slug (lower case), unique across tenants.
    /// </summary>
    public string? PortalSlug { get; private set; }

    /// <summary>
    /// Gets the custom domain (lower case), unique across tenants.
    /// </summary>
    public string? CustomDomain { get; private set; }

    /// <summary>
    /// Gets the logo URL (HTTPS).
    /// </summary>
    public string? LogoUrl { get; private set; }

    /// <summary>
    /// Gets the favicon URL (HTTPS).
    /// </summary>
    public string? FaviconUrl { get; private set; }

    /// <summary>
    /// Gets the primary color ("#rrggbb").
    /// </summary>
    public string? PrimaryColor { get; private set; }

    /// <summary>
    /// Gets the secondary color ("#rrggbb").
    /// </summary>
    public string? SecondaryColor { get; private set; }

    /// <summary>
    /// Gets the support e-mail address.
    /// </summary>
    public string? SupportEmail { get; private set; }

    /// <summary>
    /// Gets the privacy policy URL (HTTPS).
    /// </summary>
    public string? PrivacyPolicyUrl { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the portal asks for a one-time password.
    /// </summary>
    public bool RequireOtp { get; private set; }

    /// <summary>
    /// Gets a value indicating whether customers may pay invoices partially.
    /// </summary>
    public bool AllowPartialPayments { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the public address of the portal.
    /// </summary>
    /// <param name="slug">The slug, or <see langword="null"/>.</param>
    /// <param name="customDomain">The custom domain, or <see langword="null"/>.</param>
    public void SetAddress(string? slug, string? customDomain)
    {
        PortalSlug = CatalogText.Optional(slug, SlugMaxLength, nameof(slug));
        CustomDomain = CatalogText.Optional(customDomain, DomainMaxLength, nameof(customDomain));
    }

    /// <summary>
    /// Sets the branding.
    /// </summary>
    /// <param name="logoUrl">The logo URL, or <see langword="null"/>.</param>
    /// <param name="faviconUrl">The favicon URL, or <see langword="null"/>.</param>
    /// <param name="primaryColor">The primary color, or <see langword="null"/>.</param>
    /// <param name="secondaryColor">The secondary color, or <see langword="null"/>.</param>
    public void SetBranding(string? logoUrl, string? faviconUrl, string? primaryColor, string? secondaryColor)
    {
        LogoUrl = CatalogText.Optional(logoUrl, UrlMaxLength, nameof(logoUrl));
        FaviconUrl = CatalogText.Optional(faviconUrl, UrlMaxLength, nameof(faviconUrl));
        PrimaryColor = CatalogText.Optional(primaryColor, ColorLength, nameof(primaryColor));
        SecondaryColor = CatalogText.Optional(secondaryColor, ColorLength, nameof(secondaryColor));
    }

    /// <summary>
    /// Sets the support contacts.
    /// </summary>
    /// <param name="supportEmail">The support e-mail address, or <see langword="null"/>.</param>
    /// <param name="privacyPolicyUrl">The privacy policy URL, or <see langword="null"/>.</param>
    public void SetSupport(string? supportEmail, string? privacyPolicyUrl)
    {
        SupportEmail = CatalogText.Optional(supportEmail, EmailMaxLength, nameof(supportEmail));
        PrivacyPolicyUrl = CatalogText.Optional(privacyPolicyUrl, UrlMaxLength, nameof(privacyPolicyUrl));
    }

    /// <summary>
    /// Sets the portal behavior.
    /// </summary>
    /// <param name="requireOtp">Whether a one-time password is required.</param>
    /// <param name="allowPartialPayments">Whether partial payments are allowed.</param>
    public void SetBehavior(bool requireOtp, bool allowPartialPayments)
    {
        RequireOtp = requireOtp;
        AllowPartialPayments = allowPartialPayments;
    }
}
