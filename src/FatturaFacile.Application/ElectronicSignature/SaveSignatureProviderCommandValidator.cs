// <copyright file="SaveSignatureProviderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="SaveSignatureProviderCommand"/>.</summary>
public sealed class SaveSignatureProviderCommandValidator : AbstractValidator<SaveSignatureProviderCommand>
{
    private const int MaxName = 160;
    private const int MaxCredential = 8000;
    private const int MaxBaseUrl = 300;
    private const int MaxEndpoint = 200;
    private const int MaxCertificateBytes = 512 * 1024;
    private const int MaxPassword = 200;

    /// <summary>Initializes a new instance of the <see cref="SaveSignatureProviderCommandValidator"/> class.</summary>
    public SaveSignatureProviderCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            CheckIdentity(command, context);
            CheckSettings(command, context);
            CheckFlags(command, context);
            CheckCertificate(command, context);
        });
    }

    private static void CheckIdentity(SaveSignatureProviderCommand command, ValidationContext<SaveSignatureProviderCommand> context)
    {
        if (string.IsNullOrEmpty(command.Provider))
        {
            if (command.Id is null)
            {
                context.AddFailure("provider", "The provider field is required.");
            }
        }
        else if (!SignatureProviders.All.Contains(command.Provider, StringComparer.Ordinal))
        {
            context.AddFailure("provider", "The selected provider is invalid.");
        }

        if (string.IsNullOrEmpty(command.Jurisdiction))
        {
            context.AddFailure("jurisdiction", "The jurisdiction field is required.");
        }
        else if (!SignatureProviderJurisdictions.All.Contains(command.Jurisdiction, StringComparer.Ordinal))
        {
            context.AddFailure("jurisdiction", "The selected jurisdiction is invalid.");
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            context.AddFailure("name", "The name field is required.");
        }
        else if (command.Name.Length > MaxName)
        {
            context.AddFailure("name", "The name field must not be greater than 160 characters.");
        }

        foreach (var (key, value) in command.Credentials ?? new Dictionary<string, string?>(StringComparer.Ordinal))
        {
            if (value is { Length: > MaxCredential })
            {
                context.AddFailure("credentials." + key, "The credential must not be greater than 8000 characters.");
            }
        }
    }

    private static void CheckSettings(SaveSignatureProviderCommand command, ValidationContext<SaveSignatureProviderCommand> context)
    {
        if (command.BaseUrl is { } url)
        {
            if (url.Length > MaxBaseUrl)
            {
                context.AddFailure("settings.base_url", "The base url must not be greater than 300 characters.");
            }
            else if (!Uri.TryCreate(url, UriKind.Absolute, out var parsed) || !string.Equals(parsed.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
            {
                context.AddFailure("settings.base_url", "The base url must be a valid HTTPS URL.");
            }
        }

        foreach (var (key, value) in command.Endpoints ?? new Dictionary<string, string?>(StringComparer.Ordinal))
        {
            if (value is { Length: > MaxEndpoint })
            {
                context.AddFailure("settings.endpoints." + key, "The endpoint must not be greater than 200 characters.");
            }
        }
    }

    private static void CheckFlags(SaveSignatureProviderCommand command, ValidationContext<SaveSignatureProviderCommand> context)
    {
        Required(context, "is_sandbox", command.IsSandbox);
        Required(context, "is_active", command.IsActive);
        Required(context, "is_default", command.IsDefault);
    }

    private static void Required(ValidationContext<SaveSignatureProviderCommand> context, string key, bool? value)
    {
        if (value is null)
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field is required.");
        }
    }

    private static void CheckCertificate(SaveSignatureProviderCommand command, ValidationContext<SaveSignatureProviderCommand> context)
    {
        if (command.CertificatePassword is { Length: > MaxPassword })
        {
            context.AddFailure("certificate_password", "The certificate password must not be greater than 200 characters.");
        }

        if (command.Certificate is not { } certificate)
        {
            return;
        }

        if (certificate.Content.Length > MaxCertificateBytes)
        {
            context.AddFailure("certificate", "The certificate must not be greater than 512 kilobytes.");
        }

        var extension = Path.GetExtension(certificate.FileName);
        if (!string.Equals(extension, ".p12", StringComparison.OrdinalIgnoreCase) && !string.Equals(extension, ".pfx", StringComparison.OrdinalIgnoreCase))
        {
            context.AddFailure("certificate", "The certificate must be a file of type: p12, pfx.");
        }

        if (string.IsNullOrEmpty(command.CertificatePassword))
        {
            context.AddFailure("certificate_password", "The certificate password is required when a certificate is sent.");
        }
    }
}
