// <copyright file="ListDeclarationsOfIntentQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Validates <see cref="ListDeclarationsOfIntentQuery"/>: the direction and the year filters must be well formed.
/// </summary>
public sealed class ListDeclarationsOfIntentQueryValidator : AbstractValidator<ListDeclarationsOfIntentQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListDeclarationsOfIntentQueryValidator"/> class.
    /// </summary>
    public ListDeclarationsOfIntentQueryValidator()
    {
        _ = When(q => !string.IsNullOrWhiteSpace(q.Direction), () =>
            RuleFor(q => q.Direction)
                .Must(DeclarationDirections.IsValid)
                .WithMessage("The selected direction is invalid.")
                .OverridePropertyName("direction"));

        _ = When(q => !string.IsNullOrWhiteSpace(q.Year), () =>
            RuleFor(q => q.Year)
                .Must(value => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                .WithMessage("The year field must be an integer.")
                .OverridePropertyName("year"));
    }
}
