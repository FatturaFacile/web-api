// <copyright file="GetSlotAvailabilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Validates the requested day.
/// </summary>
public sealed class GetSlotAvailabilityQueryValidator : AbstractValidator<GetSlotAvailabilityQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSlotAvailabilityQueryValidator"/> class.
    /// </summary>
    public GetSlotAvailabilityQueryValidator()
    {
        _ = RuleFor(q => q.Date)
            .Must(ParkDay.IsValid)
            .WithMessage("The date field must match the format Y-m-d.")
            .OverridePropertyName("date");
    }
}
