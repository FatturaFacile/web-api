// <copyright file="DiscoverSsoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Validates <see cref="DiscoverSsoQuery"/>: an e-mail address or a domain is required.
/// </summary>
public sealed class DiscoverSsoQueryValidator : AbstractValidator<DiscoverSsoQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DiscoverSsoQueryValidator"/> class.
    /// </summary>
    public DiscoverSsoQueryValidator()
    {
        _ = RuleFor(r => r.Email).MaximumLength(254).NotEmpty().When(r => string.IsNullOrWhiteSpace(r.Domain)).OverridePropertyName("email");
        _ = RuleFor(r => r.Domain).MaximumLength(253).NotEmpty().When(r => string.IsNullOrWhiteSpace(r.Email)).OverridePropertyName("domain");
    }
}
