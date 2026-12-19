// <copyright file="SignPublicSigningCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="SignPublicSigningCommand"/>.</summary>
public sealed class SignPublicSigningCommandValidator : AbstractValidator<SignPublicSigningCommand>
{
    private static readonly string[] Methods = ["typed", "drawn", "click"];
    private static readonly string[] DocumentTypes = ["passport", "identity_card", "driving_licence", "residence_permit"];

    /// <summary>Initializes a new instance of the <see cref="SignPublicSigningCommandValidator"/> class.</summary>
    public SignPublicSigningCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ConsentTerms != true)
            {
                context.AddFailure("consent_terms", "The consent terms field must be accepted.");
            }

            if (command.ConsentLegal != true)
            {
                context.AddFailure("consent_legal", "The consent legal field must be accepted.");
            }

            if (string.IsNullOrEmpty(command.SignatureMethod) || !Methods.Contains(command.SignatureMethod, StringComparer.Ordinal))
            {
                context.AddFailure("signature_method", "The selected signature method is invalid.");
            }

            var needsData = string.Equals(command.SignatureMethod, "typed", StringComparison.Ordinal) || string.Equals(command.SignatureMethod, "drawn", StringComparison.Ordinal);
            if (needsData && string.IsNullOrEmpty(command.SignatureData))
            {
                context.AddFailure("signature_data", "The signature data field is required.");
            }

            if (command.SignatureData is { Length: > SignatureDefaults.MaxSignatureDataLength })
            {
                context.AddFailure("signature_data", "The signature data field must not be greater than 400000 characters.");
            }

            if (command.Otp is { Length: > 12 })
            {
                context.AddFailure("otp", "The otp field must not be greater than 12 characters.");
            }

            if (command.Identity is null)
            {
                return;
            }

            Limit(context, command.Identity, "id_document_number", 40);
            Limit(context, command.Identity, "fiscal_code", 32);
            Limit(context, command.Identity, "ahv_number", 32);
            if (command.Identity.TryGetValue("id_document_type", out var type) && !string.IsNullOrEmpty(type) && !DocumentTypes.Contains(type, StringComparer.Ordinal))
            {
                context.AddFailure("identity.id_document_type", "The selected identity id document type is invalid.");
            }
        });
    }

    private static void Limit(ValidationContext<SignPublicSigningCommand> context, IReadOnlyDictionary<string, string?> values, string key, int max)
    {
        if (values.TryGetValue(key, out var value) && value is { } text && text.Length > max)
        {
            context.AddFailure("identity." + key, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The identity {key.Replace('_', ' ')} field must not be greater than {max} characters."));
        }
    }
}
