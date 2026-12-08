// <copyright file="PreflightXmlQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Validates the preflight request (Laravel "XmlPreflightRequest").
/// </summary>
public sealed class PreflightXmlQueryValidator : AbstractValidator<PreflightXmlQuery>
{
    /// <summary>The largest document accepted, in characters.</summary>
    public const int MaxXmlLength = 5_000_000;

    private const int MaxSchemaLength = 30;

    /// <summary>Initializes a new instance of the <see cref="PreflightXmlQueryValidator"/> class.</summary>
    public PreflightXmlQueryValidator()
    {
        _ = RuleFor(q => q.Xml)
            .NotEmpty()
            .WithMessage("The xml field is required.")
            .MaximumLength(MaxXmlLength)
            .WithMessage("The xml field must not be greater than 5000000 characters.")
            .OverridePropertyName("xml");
        _ = RuleFor(q => q.Schema)
            .MaximumLength(MaxSchemaLength)
            .WithMessage("The schema field must not be greater than 30 characters.")
            .OverridePropertyName("schema");
    }
}
