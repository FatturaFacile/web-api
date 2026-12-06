// <copyright file="SavePortalSettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Portal;

/// <summary>
/// Creates or updates the customer portal settings of the active tenant ("PUT /api/v1/crm/portal-settings"). An absent
/// field is left unchanged, a present null clears it.
/// </summary>
public sealed record SavePortalSettingCommand : ICommand<PortalSettingDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the portal slug.
    /// </summary>
    public Optional<string?> PortalSlug { get; init; }

    /// <summary>
    /// Gets the custom domain.
    /// </summary>
    public Optional<string?> CustomDomain { get; init; }

    /// <summary>
    /// Gets the logo URL.
    /// </summary>
    public Optional<string?> LogoUrl { get; init; }

    /// <summary>
    /// Gets the favicon URL.
    /// </summary>
    public Optional<string?> FaviconUrl { get; init; }

    /// <summary>
    /// Gets the primary color.
    /// </summary>
    public Optional<string?> PrimaryColor { get; init; }

    /// <summary>
    /// Gets the secondary color.
    /// </summary>
    public Optional<string?> SecondaryColor { get; init; }

    /// <summary>
    /// Gets the support e-mail address.
    /// </summary>
    public Optional<string?> SupportEmail { get; init; }

    /// <summary>
    /// Gets the privacy policy URL.
    /// </summary>
    public Optional<string?> PrivacyPolicyUrl { get; init; }

    /// <summary>
    /// Gets the one-time password requirement.
    /// </summary>
    public Optional<bool?> RequireOtp { get; init; }

    /// <summary>
    /// Gets the partial payments flag.
    /// </summary>
    public Optional<bool?> AllowPartialPayments { get; init; }
}
