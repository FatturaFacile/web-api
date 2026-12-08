// <copyright file="SaveEbillSettingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using FluentValidation;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Validates <see cref="SaveEbillSettingCommand"/> (Laravel "EbillSettingRules").
/// </summary>
public sealed partial class SaveEbillSettingCommandValidator : AbstractValidator<SaveEbillSettingCommand>
{
    private const int IssuerNameMaxLength = 120;
    private const int BillerIdMaxLength = 30;
    private const int UrlMaxLength = 255;
    private const int ClientIdMaxLength = 190;
    private const int ClientSecretMaxLength = 2000;
    private const int PemMaxLength = 20000;
    private const int WebhookSecretMinLength = 16;
    private const int WebhookSecretMaxLength = 200;
    private const int FingerprintMaxLength = 128;

    private readonly IRepository<EbillSetting> _settings;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveEbillSettingCommandValidator"/> class.
    /// </summary>
    /// <param name="settings">The issuers, read for the provider already stored.</param>
    public SaveEbillSettingCommandValidator(IRepository<EbillSetting> settings)
    {
        _settings = settings;
        AddFlagRules();
        AddIdentityRules();
        AddChannelRules();
        AddSecretRules();
    }

    [GeneratedRegex(@"-----BEGIN CERTIFICATE-----", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CertificatePem { get; }

    [GeneratedRegex(@"-----BEGIN (RSA |EC |ENCRYPTED )?PRIVATE KEY-----", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PrivateKeyPem { get; }

    [GeneratedRegex(@"^[0-9A-Fa-f:\s]+\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Fingerprint { get; }

    private static bool IsHttpsUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var url)
        && string.Equals(url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
        && url.Host.Length > 0;

    private static bool IsOneOf(string? value, IReadOnlyList<string> allowed) => value is not null && allowed.Contains(value, StringComparer.Ordinal);

    private static bool Fits(string? value, int maxLength) => value is null || value.Length <= maxLength;

    private void AddFlagRules()
    {
        Flag(c => c.EbillEnabled, "ebill_enabled", "The ebill enabled field must be true or false.");
        Flag(c => c.AutoSendOnInvoiceIssue, "auto_send_on_invoice_issue", "The auto send on invoice issue field must be true or false.");
        Flag(c => c.AttachCourtesyPdf, "attach_courtesy_pdf", "The attach courtesy pdf field must be true or false.");
    }

    private void AddIdentityRules()
    {
        Sent(c => c.IssuerName, v => Fits(v, IssuerNameMaxLength), "issuer_name", "The issuer name field must not be greater than 120 characters.");
        _ = RuleFor(c => c.BillerId)
            .Must(v => !string.IsNullOrEmpty(v.Value))
            .WithMessage("The biller id field is required.")
            .When(c => c.EbillEnabled.Value == true)
            .OverridePropertyName("biller_id");
        Sent(c => c.BillerId, v => v is null || (v.Length <= BillerIdMaxLength && BillerIdValidator.IsValid(v)), "biller_id", "The biller id is not a valid Biller ID.");
    }

    private void AddChannelRules()
    {
        Sent(c => c.Provider, v => IsOneOf(v, EbillProviders.All), "provider", "The selected provider is invalid.");
        Sent(c => c.ChannelProtocol, v => IsOneOf(v, EbillProtocols.All), "channel_protocol", "The selected channel protocol is invalid.");
        _ = RuleFor(c => c.ApiBaseUrl)
            .MustAsync(async (command, url, cancellationToken) => !string.IsNullOrEmpty(url.Value) || !await UsesRealProviderAsync(command, cancellationToken).ConfigureAwait(false))
            .WithMessage("The api base url field is required.")
            .When(c => c.EbillEnabled.Value == true)
            .OverridePropertyName("api_base_url");
        Sent(c => c.ApiBaseUrl, v => v is null || (v.Length <= UrlMaxLength && IsHttpsUrl(v)), "api_base_url", "The api base url field must be a valid https URL.");
        Sent(c => c.ClientId, v => Fits(v, ClientIdMaxLength), "client_id", "The client id field must not be greater than 190 characters.");
        Sent(c => c.WebhookAuthMode, v => IsOneOf(v, EbillWebhookAuthModes.All), "webhook_auth_mode", "The selected webhook auth mode is invalid.");
        Sent(c => c.WebhookMtlsFingerprint, v => v is null || (v.Length <= FingerprintMaxLength && Fingerprint.IsMatch(v)), "webhook_mtls_fingerprint", "The webhook mtls fingerprint field format is invalid.");
        Sent(c => c.DefaultEbinterfaceVersion, v => IsOneOf(v, EbillDocumentVersions.All), "default_ebinterface_version", "The selected default ebinterface version is invalid.");
    }

    private void AddSecretRules()
    {
        _ = RuleFor(c => c.ClientSecret)
            .Must(v => Fits(v, ClientSecretMaxLength))
            .WithMessage("The client secret field must not be greater than 2000 characters.")
            .OverridePropertyName("client_secret");
        _ = RuleFor(c => c.SigningCertificatePem)
            .Must(v => v is null || (v.Length <= PemMaxLength && CertificatePem.IsMatch(v)))
            .WithMessage("The signing certificate pem field format is invalid.")
            .OverridePropertyName("signing_certificate_pem");
        _ = RuleFor(c => c.PrivateKeyPem)
            .Must(v => v is null || (v.Length <= PemMaxLength && PrivateKeyPem.IsMatch(v)))
            .WithMessage("The private key pem field format is invalid.")
            .OverridePropertyName("private_key_pem");
        _ = RuleFor(c => c.WebhookSecret)
            .Must(v => v is null || v.Length is >= WebhookSecretMinLength and <= WebhookSecretMaxLength)
            .WithMessage("The webhook secret field must be between 16 and 200 characters.")
            .OverridePropertyName("webhook_secret");
    }

    private async Task<bool> UsesRealProviderAsync(SaveEbillSettingCommand command, CancellationToken cancellationToken)
    {
        // Without a provider in the payload the stored one applies; a new issuer starts on the sandbox simulator.
        var provider = command.Provider.Value;
        if (provider is null && !command.NewIssuer)
        {
            provider = command.IssuerId is { } id
                ? (await _settings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.Provider
                : (await new EbillSettingStore(_settings).ListAsync(cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.Provider;
        }

        return provider is not null && !string.Equals(provider, EbillProviders.SandboxSimulator, StringComparison.Ordinal);
    }

    private void Flag(Expression<Func<SaveEbillSettingCommand, Optional<bool?>>> field, string name, string message)
    {
        var read = field.Compile();
        _ = RuleFor(field)
            .Must(value => value.Value is not null)
            .WithMessage(message)
            .When(c => read(c).HasValue)
            .OverridePropertyName(name);
    }

    private void Sent(Expression<Func<SaveEbillSettingCommand, Optional<string?>>> field, Func<string?, bool> accepts, string name, string message)
    {
        var read = field.Compile();
        _ = RuleFor(field)
            .Must(value => accepts(value.Value))
            .WithMessage(message)
            .When(c => read(c).HasValue)
            .OverridePropertyName(name);
    }
}
