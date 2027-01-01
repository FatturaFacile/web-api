// <copyright file="SaveVendorRatingProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SaveVendorRatingProfileCommand"/>.</summary>
public sealed class SaveVendorRatingProfileCommandValidator : AbstractValidator<SaveVendorRatingProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveVendorRatingProfileCommandValidator"/> class.</summary>
    public SaveVendorRatingProfileCommandValidator()
    {
        _ = RuleFor(c => c.Input).NotNull();
        _ = RuleFor(c => c.Input.Weights).NotNull();
        _ = RuleFor(c => c.Input.Thresholds).NotNull();
        _ = When(
            c => c.Input?.Weights is not null,
            () =>
            {
                _ = RuleFor(c => c.Input.Weights!.Delivery).NotNull();
                _ = RuleFor(c => c.Input.Weights!.Quality).NotNull();
                _ = RuleFor(c => c.Input.Weights!.Price).NotNull();
                _ = RuleFor(c => c.Input.Weights!.Compliance).NotNull();
            });
        _ = When(
            c => c.Input?.Thresholds is not null,
            () =>
            {
                _ = RuleFor(c => c.Input.Thresholds!.A).NotNull();
                _ = RuleFor(c => c.Input.Thresholds!.B).NotNull();
                _ = RuleFor(c => c.Input.Thresholds!.C).NotNull();
            });
    }
}
