// <copyright file="SaveEbillBillerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.SwissEbill;
using FluentValidation;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Validates <see cref="SaveEbillBillerCommand"/>.</summary>
public sealed partial class SaveEbillBillerCommandValidator : AbstractValidator<SaveEbillBillerCommand>
{
    private const int BillerIdMax = 20;
    private const int BillerNameMax = 160;
    private const int IdentifierMax = 20;
    private const int UrlMax = 255;
    private const int ClientIdMax = 190;
    private const int ClientSecretMax = 500;
    private const int PemMax = 20000;
    private const int WebhookSecretMin = 16;
    private const int WebhookSecretMax = 200;
    private const int DelayMax = 720;

    /// <summary>Initializes a new instance of the <see cref="SaveEbillBillerCommandValidator"/> class.</summary>
    public SaveEbillBillerCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    [GeneratedRegex(@"^CH\d{2}[A-Za-z0-9 ]{15,28}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Iban { get; }

    [GeneratedRegex(@"^(CH|LI)\d{2}[A-Za-z0-9 ]{15,28}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex QrIban { get; }

    private static string Label(string field) => field.Replace('_', ' ');

    private static void Validate(SaveEbillBillerCommand command, ValidationContext<SaveEbillBillerCommand> context)
    {
        var creating = command.Id is null;
        Text(context, "biller_id", command.BillerId, BillerIdMax, required: true, creating);
        Text(context, "biller_name", command.BillerName, BillerNameMax, required: true, creating);
        Text(context, "uid_che", command.UidChe, IdentifierMax, required: false, creating);
        Text(context, "vat_number_che", command.VatNumberChe, IdentifierMax, required: false, creating);
        OneOf(context, "network_partner", command.NetworkPartner, EbillNetworks.All);
        OneOf(context, "provider", command.Provider, EbillProviders.All);
        OneOf(context, "fallback_channel", command.FallbackChannel, EbillFallbackChannels.All);
        Url(context, command.ApiBaseUrl);
        Text(context, "client_id", command.ClientId, ClientIdMax, required: false, creating);
        Text(context, "client_secret", command.ClientSecret, ClientSecretMax, required: false, creating);
        Text(context, "signing_certificate_pem", command.SigningCertificatePem, PemMax, required: false, creating);
        Text(context, "private_key_pem", command.PrivateKeyPem, PemMax, required: false, creating);
        Pattern(context, "default_iban", command.DefaultIban, Iban);
        Pattern(context, "default_qr_iban", command.DefaultQrIban, QrIban);
        Flag(context, "standing_approval_enabled", command.StandingApprovalEnabled);
        Flag(context, "attach_courtesy_pdf", command.AttachCourtesyPdf);
        Flag(context, "active", command.Active);
        Delay(context, command.FallbackDelayHours);
        Secret(context, command.WebhookSecret);
    }

    private static void Text(ValidationContext<SaveEbillBillerCommand> context, string field, Optional<string?> value, int max, bool required, bool creating)
    {
        if (!value.HasValue || value.Value is null)
        {
            if (required && (creating || value.HasValue))
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }

            return;
        }

        if (value.Value.Length > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max} characters."));
        }
    }

    private static void OneOf(ValidationContext<SaveEbillBillerCommand> context, string field, Optional<string?> value, IReadOnlyList<string> allowed)
    {
        if (value.HasValue && (value.Value is null || !allowed.Contains(value.Value, StringComparer.Ordinal)))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    private static void Url(ValidationContext<SaveEbillBillerCommand> context, Optional<string?> value)
    {
        if (!value.HasValue || value.Value is null)
        {
            return;
        }

        if (value.Value.Length > UrlMax)
        {
            context.AddFailure("api_base_url", string.Create(CultureInfo.InvariantCulture, $"The api base url field must not be greater than {UrlMax} characters."));
        }
        else if (!Uri.TryCreate(value.Value, UriKind.Absolute, out var uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            context.AddFailure("api_base_url", "The api base url field must be a valid URL.");
        }
    }

    private static void Pattern(ValidationContext<SaveEbillBillerCommand> context, string field, Optional<string?> value, Regex expected)
    {
        if (value.HasValue && value.Value is not null && !expected.IsMatch(value.Value))
        {
            context.AddFailure(field, $"The {Label(field)} field format is invalid.");
        }
    }

    private static void Flag(ValidationContext<SaveEbillBillerCommand> context, string field, Optional<bool?> value)
    {
        if (value.HasValue && value.Value is null)
        {
            context.AddFailure(field, $"The {Label(field)} field must be true or false.");
        }
    }

    private static void Delay(ValidationContext<SaveEbillBillerCommand> context, Optional<int?> value)
    {
        if (!value.HasValue)
        {
            return;
        }

        if (value.Value is null)
        {
            context.AddFailure("fallback_delay_hours", "The fallback delay hours field must be an integer.");
        }
        else if (value.Value is < 0)
        {
            context.AddFailure("fallback_delay_hours", "The fallback delay hours field must be at least 0.");
        }
        else if (value.Value > DelayMax)
        {
            context.AddFailure("fallback_delay_hours", string.Create(CultureInfo.InvariantCulture, $"The fallback delay hours field must not be greater than {DelayMax}."));
        }
    }

    private static void Secret(ValidationContext<SaveEbillBillerCommand> context, Optional<string?> value)
    {
        if (!value.HasValue || value.Value is null)
        {
            return;
        }

        if (value.Value.Length < WebhookSecretMin)
        {
            context.AddFailure("webhook_secret", string.Create(CultureInfo.InvariantCulture, $"The webhook secret field must be at least {WebhookSecretMin} characters."));
        }
        else if (value.Value.Length > WebhookSecretMax)
        {
            context.AddFailure("webhook_secret", string.Create(CultureInfo.InvariantCulture, $"The webhook secret field must not be greater than {WebhookSecretMax} characters."));
        }
    }
}
