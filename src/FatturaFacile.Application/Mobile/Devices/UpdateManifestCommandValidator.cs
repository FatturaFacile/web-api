// <copyright file="UpdateManifestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Validates <see cref="UpdateManifestCommand"/>.
/// </summary>
public sealed class UpdateManifestCommandValidator : AbstractValidator<UpdateManifestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateManifestCommandValidator"/> class.</summary>
    public UpdateManifestCommandValidator()
    {
        _ = RuleFor(c => c.Entities)
            .NotNull()
            .WithMessage("The entities field is required.");
        _ = RuleFor(c => c.Entities)
            .Must(entities => entities!.Count > 0)
            .WithMessage("The entities field must have at least 1 items.")
            .When(c => c.Entities is not null);
        _ = RuleForEach(c => c.Entities).ChildRules(entity =>
        {
            _ = entity.RuleFor(e => e.EntityName)
                .NotEmpty()
                .WithMessage("The entity name field is required.");
            _ = entity.RuleFor(e => e.EntityName)
                .MaximumLength(MobileOfflineCacheManifest.EntityNameMaxLength)
                .WithMessage("The entity name field must not be greater than 60 characters.");
            _ = entity.RuleFor(e => e.RecordCount)
                .NotNull()
                .WithMessage("The record count field is required.");
            _ = entity.RuleFor(e => e.RecordCount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("The record count field must be at least 0.");
            _ = entity.RuleFor(e => e.StorageBytes)
                .NotNull()
                .WithMessage("The storage bytes field is required.");
            _ = entity.RuleFor(e => e.StorageBytes)
                .GreaterThanOrEqualTo(0)
                .WithMessage("The storage bytes field must be at least 0.");
        }).When(c => c.Entities is not null);
    }
}
