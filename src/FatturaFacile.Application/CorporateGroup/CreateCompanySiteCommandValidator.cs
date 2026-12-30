// <copyright file="CreateCompanySiteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Validates <see cref="CreateCompanySiteCommand"/>.</summary>
public sealed class CreateCompanySiteCommandValidator : AbstractValidator<CreateCompanySiteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCompanySiteCommandValidator"/> class.</summary>
    public CreateCompanySiteCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().MaximumLength(30);
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(255);
        _ = RuleFor(c => c.SiteType)
            .Must(type => type is null || CompanySiteTypes.All.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected site type is invalid.");
        _ = RuleFor(c => c.AddressLine).MaximumLength(255);
        _ = RuleFor(c => c.City).MaximumLength(120);
        _ = RuleFor(c => c.PostalCode).MaximumLength(20);
        _ = RuleFor(c => c.Province).MaximumLength(10);
        _ = RuleFor(c => c.Country).Length(2);
    }
}
