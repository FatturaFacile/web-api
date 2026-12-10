// <copyright file="UpdateWorkSiteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Validates <see cref="UpdateWorkSiteCommand"/>: a field that is sent must hold a value ("sometimes" without "nullable").
/// </summary>
public sealed class UpdateWorkSiteCommandValidator : AbstractValidator<UpdateWorkSiteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkSiteCommandValidator"/> class.</summary>
    public UpdateWorkSiteCommandValidator()
    {
        _ = RuleFor(c => c.Name.Value)
            .NotEmpty()
            .WithMessage("The name field must be a string.")
            .MaximumLength(WorkSite.NameMaxLength)
            .WithMessage("The name field must not be greater than 150 characters.")
            .When(c => c.Name.HasValue)
            .OverridePropertyName("name");
        _ = RuleFor(c => c.Latitude.Value)
            .NotNull()
            .WithMessage("The latitude field must be a number.")
            .InclusiveBetween(-90m, 90m)
            .WithMessage("The latitude field must be between -90 and 90.")
            .When(c => c.Latitude.HasValue)
            .OverridePropertyName("latitude");
        _ = RuleFor(c => c.Longitude.Value)
            .NotNull()
            .WithMessage("The longitude field must be a number.")
            .InclusiveBetween(-180m, 180m)
            .WithMessage("The longitude field must be between -180 and 180.")
            .When(c => c.Longitude.HasValue)
            .OverridePropertyName("longitude");
        _ = RuleFor(c => c.RadiusMeters.Value)
            .NotNull()
            .WithMessage("The radius meters field must be an integer.")
            .InclusiveBetween(WorkSite.MinRadiusMeters, WorkSite.MaxRadiusMeters)
            .WithMessage("The radius meters field must be between 10 and 5000.")
            .When(c => c.RadiusMeters.HasValue)
            .OverridePropertyName("radius_meters");
        _ = RuleFor(c => c.IsActive.Value)
            .NotNull()
            .WithMessage("The is active field must be true or false.")
            .When(c => c.IsActive.HasValue)
            .OverridePropertyName("is_active");
    }
}
