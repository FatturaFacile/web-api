// <copyright file="SaveNotificationBrandingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="SaveNotificationBrandingCommand"/>.</summary>
public sealed class SaveNotificationBrandingCommandValidator : AbstractValidator<SaveNotificationBrandingCommand>
{
    private const string HexColor = "^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$";

    /// <summary>Initializes a new instance of the <see cref="SaveNotificationBrandingCommandValidator"/> class.</summary>
    public SaveNotificationBrandingCommandValidator()
    {
        _ = RuleFor(c => c.LogoUrl).MaximumLength(500)
            .Must(IsWebAddress)
            .OverridePropertyName("logo_url");
        _ = RuleFor(c => c.PrimaryColor).NotEmpty().Matches(HexColor).OverridePropertyName("primary_color");
        _ = RuleFor(c => c.SecondaryColor).NotEmpty().Matches(HexColor).OverridePropertyName("secondary_color");
        _ = RuleFor(c => c.FooterText).MaximumLength(1000).OverridePropertyName("footer_text");
        _ = RuleFor(c => c.SenderName).MaximumLength(120).OverridePropertyName("sender_name");
        _ = RuleFor(c => c.SenderEmail).EmailAddress().MaximumLength(160).OverridePropertyName("sender_email");
    }

    private static bool IsWebAddress(string? url) =>
        url is null
        || (Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)));
}
