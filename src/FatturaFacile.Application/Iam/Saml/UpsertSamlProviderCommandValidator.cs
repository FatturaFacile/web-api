// <copyright file="UpsertSamlProviderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Validates <see cref="UpsertSamlProviderCommand"/>.
/// </summary>
public sealed class UpsertSamlProviderCommandValidator : AbstractValidator<UpsertSamlProviderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertSamlProviderCommandValidator"/> class.
    /// </summary>
    public UpsertSamlProviderCommandValidator()
    {
        _ = RuleFor(r => r.Name.Value).NotEmpty().MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(r => r.AllowedEmailDomains.Value)
            .NotNull()
            .Must(v => v is { Count: >= 1 and <= 50 })
            .WithMessage("The allowed email domains field must have between 1 and 50 items.")
            .OverridePropertyName("allowed_email_domains");
        _ = RuleFor(r => r.AllowedEmailDomains.Value)
            .Must(domains => domains!.All(SsoValidationRules.IsDomain))
            .WithMessage("The allowed email domains contain an invalid domain.")
            .When(r => r.AllowedEmailDomains.Value is not null)
            .OverridePropertyName("allowed_email_domains");

        Url(r => r.IdpMetadataUrl, "idp_metadata_url");
        Url(r => r.IdpSsoUrl, "idp_sso_url");
        Url(r => r.IdpSloUrl, "idp_slo_url");
        Text(r => r.IdpMetadataXml, "idp_metadata_xml", 1_048_576);
        Text(r => r.IdpEntityId, "idp_entity_id", 500);
        Text(r => r.EmailAttribute, "email_attribute", 255);
        Text(r => r.NameAttribute, "name_attribute", 255);
        Text(r => r.RoleAttribute, "role_attribute", 255);
        Text(r => r.SpPrivateKey, "sp_private_key", 10_000);
        Text(r => r.SpCertificate, "sp_certificate", 10_000);

        _ = When(r => r.IdpCertificates.Value is not null, () =>
            RuleFor(r => r.IdpCertificates.Value!)
                .Must(c => c.Count <= 5)
                .WithMessage("The idp certificates must not have more than 5 items.")
                .Must(c => c.All(x => x is { Length: <= 10_000 }))
                .WithMessage("An idp certificate is too long.")
                .OverridePropertyName("idp_certificates"));
        _ = When(r => r.DefaultRole.HasValue && r.DefaultRole.Value is not null, () =>
            RuleFor(r => r.DefaultRole.Value)
                .Must(SsoRoles.IsAssignable)
                .WithMessage("The selected default role is invalid.")
                .OverridePropertyName("default_role"));
        _ = When(r => r.RoleMapping.Value is not null, () =>
            RuleFor(r => r.RoleMapping.Value!)
                .Must(m => m.Count <= 100)
                .WithMessage("The role mapping must not have more than 100 items.")
                .Must(m => m.Values.All(v => SsoRoles.IsAssignable(v)))
                .WithMessage("The role mapping contains an invalid role.")
                .OverridePropertyName("role_mapping"));
    }

    private void Url(Func<UpsertSamlProviderCommand, Optional<string?>> selector, string name) =>
        _ = When(r => selector(r).HasValue && !string.IsNullOrEmpty(selector(r).Value), () =>
            RuleFor(r => selector(r).Value)
                .MaximumLength(2000)
                .Must(SsoValidationRules.IsSecureUrl)
                .WithMessage($"The {name.Replace('_', ' ')} must be a valid https URL.")
                .OverridePropertyName(name));

    private void Text(Func<UpsertSamlProviderCommand, Optional<string?>> selector, string name, int max) =>
        _ = When(r => selector(r).HasValue, () =>
            RuleFor(r => selector(r).Value).MaximumLength(max).OverridePropertyName(name));
}
