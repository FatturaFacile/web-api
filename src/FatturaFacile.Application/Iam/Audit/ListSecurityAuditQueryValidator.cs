// <copyright file="ListSecurityAuditQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// Validates <see cref="ListSecurityAuditQuery"/>.
/// </summary>
public sealed class ListSecurityAuditQueryValidator : AbstractValidator<ListSecurityAuditQuery>
{
    /// <summary>
    /// The authentication methods an audit filter accepts.
    /// </summary>
    public static readonly IReadOnlyList<string> AuthMethods = ["password", "sso", "sso_saml", "sso_oidc", "passkey"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListSecurityAuditQueryValidator"/> class.
    /// </summary>
    public ListSecurityAuditQueryValidator()
    {
        _ = RuleFor(r => r.To)
            .GreaterThanOrEqualTo(r => r.From!.Value)
            .When(r => r.From is not null && r.To is not null)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(r => r.EventType).MaximumLength(2000).OverridePropertyName("event_type");
        _ = RuleFor(r => r.Status)
            .Must(s => string.Equals(s, "success", StringComparison.Ordinal) || string.Equals(s, "failure", StringComparison.Ordinal))
            .When(r => r.Status is not null)
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
        _ = RuleFor(r => r.AuthMethod)
            .Must(m => AuthMethods.Contains(m!, StringComparer.Ordinal))
            .When(r => r.AuthMethod is not null)
            .WithMessage("The selected auth method is invalid.")
            .OverridePropertyName("auth_method");
        _ = RuleFor(r => r.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(r => r.PerPage).InclusiveBetween(5, 100).OverridePropertyName("per_page");
    }
}
