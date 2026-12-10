// <copyright file="CreateWorkSiteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Validates <see cref="CreateWorkSiteCommand"/>.
/// </summary>
public sealed class CreateWorkSiteCommandValidator : AbstractValidator<CreateWorkSiteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkSiteCommandValidator"/> class.</summary>
    public CreateWorkSiteCommandValidator()
    {
        _ = RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("The name field is required.");
        _ = RuleFor(c => c.Name)
            .MaximumLength(WorkSite.NameMaxLength)
            .WithMessage("The name field must not be greater than 150 characters.");
        _ = RuleFor(c => c.Latitude)
            .NotNull()
            .WithMessage("The latitude field is required.");
        _ = RuleFor(c => c.Latitude)
            .InclusiveBetween(-90m, 90m)
            .WithMessage("The latitude field must be between -90 and 90.")
            .When(c => c.Latitude is not null);
        _ = RuleFor(c => c.Longitude)
            .NotNull()
            .WithMessage("The longitude field is required.");
        _ = RuleFor(c => c.Longitude)
            .InclusiveBetween(-180m, 180m)
            .WithMessage("The longitude field must be between -180 and 180.")
            .When(c => c.Longitude is not null);
        _ = RuleFor(c => c.RadiusMeters)
            .InclusiveBetween(WorkSite.MinRadiusMeters, WorkSite.MaxRadiusMeters)
            .WithMessage("The radius meters field must be between 10 and 5000.")
            .When(c => c.RadiusMeters is not null)
            .OverridePropertyName("radius_meters");
    }
}
