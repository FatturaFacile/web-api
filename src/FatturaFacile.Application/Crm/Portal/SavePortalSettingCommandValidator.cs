// <copyright file="SavePortalSettingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Portal;

/// <summary>
/// Validates <see cref="SavePortalSettingCommand"/> with the rules of Laravel "UpdatePortalSettingRequest" (the slug and
/// the domain are compared in lower case and must be unused by other tenants).
/// </summary>
public sealed partial class SavePortalSettingCommandValidator : OptionalFieldValidator<SavePortalSettingCommand>
{
    private readonly IPortalAddressDirectory _directory;

    /// <summary>
    /// Initializes a new instance of the <see cref="SavePortalSettingCommandValidator"/> class.
    /// </summary>
    /// <param name="directory">The portal address directory.</param>
    public SavePortalSettingCommandValidator(IPortalAddressDirectory directory)
    {
        _directory = directory;

        Pattern(c => c.PortalSlug, "portal_slug", PortalSetting.SlugMaxLength, SlugPattern);
        _ = When(c => c.PortalSlug.Value is not null, () =>
            RuleFor(c => c.PortalSlug.Value)
                .MustAsync((slug, cancellationToken) => IsFreeAsync(_directory.IsSlugTakenAsync, slug, cancellationToken))
                .WithMessage("The portal slug has already been taken.")
                .OverridePropertyName("portal_slug"));
        Pattern(c => c.CustomDomain, "custom_domain", PortalSetting.DomainMaxLength, DomainPattern);
        _ = When(c => c.CustomDomain.Value is not null, () =>
            RuleFor(c => c.CustomDomain.Value)
                .MustAsync((domain, cancellationToken) => IsFreeAsync(_directory.IsDomainTakenAsync, domain, cancellationToken))
                .WithMessage("The custom domain has already been taken.")
                .OverridePropertyName("custom_domain"));
        HttpsUrl(c => c.LogoUrl, "logo_url");
        HttpsUrl(c => c.FaviconUrl, "favicon_url");
        HttpsUrl(c => c.PrivacyPolicyUrl, "privacy_policy_url");
        Pattern(c => c.PrimaryColor, "primary_color", PortalSetting.ColorLength, ColorPattern);
        Pattern(c => c.SecondaryColor, "secondary_color", PortalSetting.ColorLength, ColorPattern);
        Email(c => c.SupportEmail, "support_email", PortalSetting.EmailMaxLength);
        _ = RuleFor(c => c.RequireOtp.Value).NotNull().WithMessage("The require otp field must be true or false.").When(c => c.RequireOtp.HasValue).OverridePropertyName("require_otp");
        _ = RuleFor(c => c.AllowPartialPayments.Value).NotNull().WithMessage("The allow partial payments field must be true or false.").When(c => c.AllowPartialPayments.HasValue).OverridePropertyName("allow_partial_payments");
    }

    [GeneratedRegex("^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SlugPattern { get; }

    [GeneratedRegex(@"^(?=.{1,253}$)([a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z]{2,}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DomainPattern { get; }

    [GeneratedRegex("^#[0-9a-fA-F]{6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ColorPattern { get; }

    private static async Task<bool> IsFreeAsync(Func<string, CancellationToken, Task<bool>> isTaken, string? value, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(value) || !await isTaken(value.ToLowerInvariant(), cancellationToken).ConfigureAwait(false);

    private void Pattern(Func<SavePortalSettingCommand, Optional<string?>> get, string field, int max, Regex format)
    {
        Text(get, field, max);
        _ = RuleFor(c => get(c).Value)
            .Must(value => value is null || format.IsMatch(value))
            .WithMessage($"The {Label(field)} field format is invalid.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }

    private void HttpsUrl(Func<SavePortalSettingCommand, Optional<string?>> get, string field)
    {
        Text(get, field, PortalSetting.UrlMaxLength);
        _ = RuleFor(c => get(c).Value)
            .Must(value => value is null || (Uri.TryCreate(value, UriKind.Absolute, out var uri) && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)))
            .WithMessage($"The {Label(field)} field must be a valid URL.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }
}
