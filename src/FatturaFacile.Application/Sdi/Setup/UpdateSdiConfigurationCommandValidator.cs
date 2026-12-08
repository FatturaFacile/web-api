// <copyright file="UpdateSdiConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Sdi;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Setup;

/// <summary>
/// Validates <see cref="UpdateSdiConfigurationCommand"/>.
/// </summary>
public sealed partial class UpdateSdiConfigurationCommandValidator : AbstractValidator<UpdateSdiConfigurationCommand>
{
    /// <summary>The largest certificate accepted (512 kB).</summary>
    public const int CertificateMaxBytes = 512 * 1024;

    private const int TextMaxLength = 255;
    private const int FiscalCodeMaxLength = 28;
    private const int CountryLength = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSdiConfigurationCommandValidator"/> class.
    /// </summary>
    public UpdateSdiConfigurationCommandValidator()
    {
        Sent(c => c.TransmitterCountryCode, v => v is { Length: CountryLength }, "transmitter_country_code", "The transmitter country code field must be 2 characters.");
        Sent(c => c.TransmitterFiscalCode, v => v is null || v.Length <= FiscalCodeMaxLength, "transmitter_fiscal_code", "The transmitter fiscal code field must not be greater than 28 characters.");
        Sent(c => c.ChannelType, v => v is null || SdiChannelTypes.All.Contains(v, StringComparer.Ordinal), "channel_type", "The selected channel type is invalid.");
        Sent(c => c.DefaultCodiceDestinatario, v => v is not null && RecipientCode.IsMatch(v), "default_codice_destinatario", "The default codice destinatario field format is invalid.");
        Sent(c => c.PecAddress, v => v is null || (v.Length <= TextMaxLength && IsEmail(v)), "pec_address", "The pec address field must be a valid email address.");
        Sent(c => c.SignatureMode, v => v is not null && SdiSignatureModes.All.Contains(v, StringComparer.Ordinal), "signature_mode", "The selected signature mode is invalid.");
        Sent(c => c.CertificateReference, v => v is null || v.Length <= TextMaxLength, "certificate_reference", "The certificate reference field must not be greater than 255 characters.");
        _ = RuleFor(c => c.Certificate)
            .Must(file => file is null || (file.Value.Length is > 0 and <= CertificateMaxBytes))
            .WithMessage("The certificate field must be a file of at most 512 kilobytes.")
            .OverridePropertyName("certificate");
        _ = RuleFor(c => c.CertificatePassword)
            .NotEmpty()
            .WithMessage("The certificate password field is required when certificate is present.")
            .When(c => c.Certificate is not null)
            .OverridePropertyName("certificate_password");
        _ = RuleFor(c => c.CertificatePassword)
            .MaximumLength(TextMaxLength)
            .WithMessage("The certificate password field must not be greater than 255 characters.")
            .OverridePropertyName("certificate_password");
    }

    [GeneratedRegex(@"^([A-Z0-9]{7}|[A-Z0-9]{6}|XXXXXXX)\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex RecipientCode { get; }

    private static bool IsEmail(string value)
    {
        var at = value.IndexOf('@', StringComparison.Ordinal);
        return at > 0 && at < value.Length - 1 && !value[(at + 1)..].Contains('@', StringComparison.Ordinal);
    }

    private void Sent(Expression<Func<UpdateSdiConfigurationCommand, Optional<string?>>> field, Func<string?, bool> accepts, string name, string message)
    {
        var read = field.Compile();
        _ = RuleFor(field)
            .Must(value => accepts(value.Value))
            .WithMessage(message)
            .When(c => read(c).HasValue)
            .OverridePropertyName(name);
    }
}
