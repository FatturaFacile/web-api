// <copyright file="GetDockAvailabilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="GetDockAvailabilityQuery"/> (the day, cargo and equipment of the matrix).</summary>
public sealed class GetDockAvailabilityQueryValidator : AbstractValidator<GetDockAvailabilityQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDockAvailabilityQueryValidator"/> class.</summary>
    public GetDockAvailabilityQueryValidator()
    {
        _ = RuleFor(q => q.Date).NotEmpty().Must(DockFilterRules.IsDay).OverridePropertyName("date");
        _ = RuleFor(q => q.PalletCount).InclusiveBetween(0, 100_000).OverridePropertyName("pallet_count");
        _ = RuleFor(q => q.ParcelCount).InclusiveBetween(0, 1_000_000).OverridePropertyName("parcel_count");
        _ = RuleForEach(q => q.Equipment).Must(DockStatuses.Equipment.Contains).OverridePropertyName("equipment");
    }
}
