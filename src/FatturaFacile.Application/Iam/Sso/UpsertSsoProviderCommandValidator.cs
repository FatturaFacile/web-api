// <copyright file="UpsertSsoProviderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Validates <see cref="UpsertSsoProviderCommand"/>.
/// </summary>
public sealed class UpsertSsoProviderCommandValidator : AbstractValidator<UpsertSsoProviderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertSsoProviderCommandValidator"/> class.
    /// </summary>
    public UpsertSsoProviderCommandValidator()
    {
        _ = RuleFor(r => r.Name.Value).NotEmpty().MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(r => r.Issuer.Value).NotEmpty().MaximumLength(500).Must(SsoValidationRules.IsSecureUrl).WithMessage("The issuer must be a valid https URL.").OverridePropertyName("issuer");
        _ = RuleFor(r => r.RedirectUri.Value).NotEmpty().MaximumLength(2000).Must(SsoValidationRules.IsSecureUrl).WithMessage("The redirect uri must be a valid https URL.").OverridePropertyName("redirect_uri");
        _ = RuleFor(r => r.ClientId.Value).NotEmpty().MaximumLength(255).OverridePropertyName("client_id");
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

        Url(r => r.AuthorizationEndpoint, "authorization_endpoint");
        Url(r => r.TokenEndpoint, "token_endpoint");
        Url(r => r.JwksUri, "jwks_uri");
        Url(r => r.EndSessionEndpoint, "end_session_endpoint");
        Url(r => r.PostLogoutRedirectUri, "post_logout_redirect_uri");

        _ = When(r => r.TokenEndpointAuthMethod.HasValue && r.TokenEndpointAuthMethod.Value is not null, () =>
            RuleFor(r => r.TokenEndpointAuthMethod.Value)
                .Must(v => string.Equals(v, "client_secret_post", StringComparison.Ordinal) || string.Equals(v, "client_secret_basic", StringComparison.Ordinal))
                .WithMessage("The selected token endpoint auth method is invalid.")
                .OverridePropertyName("token_endpoint_auth_method"));
        _ = When(r => r.ClientSecret.HasValue, () =>
            RuleFor(r => r.ClientSecret.Value).MaximumLength(2000).OverridePropertyName("client_secret"));
        _ = When(r => r.Scopes.HasValue, () =>
            RuleFor(r => r.Scopes.Value)
                .MaximumLength(255)
                .Must(SsoValidationRules.HasOpenIdScope)
                .WithMessage("The scopes must include openid.")
                .OverridePropertyName("scopes"));
        _ = When(r => r.RoleClaim.HasValue, () =>
            RuleFor(r => r.RoleClaim.Value).MaximumLength(120).OverridePropertyName("role_claim"));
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

    private void Url(Func<UpsertSsoProviderCommand, Optional<string?>> selector, string name) =>
        _ = When(r => selector(r).HasValue && !string.IsNullOrEmpty(selector(r).Value), () =>
            RuleFor(r => selector(r).Value)
                .MaximumLength(2000)
                .Must(SsoValidationRules.IsSecureUrl)
                .WithMessage($"The {name.Replace('_', ' ')} must be a valid https URL.")
                .OverridePropertyName(name));
}
