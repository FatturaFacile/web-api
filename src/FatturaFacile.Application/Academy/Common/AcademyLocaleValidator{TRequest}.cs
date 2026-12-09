// <copyright file="AcademyLocaleValidator{TRequest}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FluentValidation;

namespace FatturaFacile.Application.Academy.Common;

/// <summary>
/// Validates the optional language of a request (Laravel "AcademyLocaleRequest").
/// </summary>
/// <typeparam name="TRequest">The request.</typeparam>
public abstract class AcademyLocaleValidator<TRequest> : AbstractValidator<TRequest>
    where TRequest : IAcademyLocaleRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AcademyLocaleValidator{TRequest}"/> class.
    /// </summary>
    protected AcademyLocaleValidator()
    {
        _ = RuleFor(r => r.Locale)
            .Must(locale => string.IsNullOrWhiteSpace(locale) || AcademyLocales.Accepted.Contains(locale.Trim(), StringComparer.Ordinal))
            .WithMessage("The selected locale is invalid.")
            .OverridePropertyName("locale");
    }
}
