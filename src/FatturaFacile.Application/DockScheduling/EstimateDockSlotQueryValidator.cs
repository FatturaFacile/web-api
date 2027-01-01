// <copyright file="EstimateDockSlotQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="EstimateDockSlotQuery"/> (the cargo of the estimate).</summary>
public sealed class EstimateDockSlotQueryValidator : AbstractValidator<EstimateDockSlotQuery>
{
    /// <summary>Initializes a new instance of the <see cref="EstimateDockSlotQueryValidator"/> class.</summary>
    public EstimateDockSlotQueryValidator()
    {
        _ = RuleFor(q => q.PalletCount).InclusiveBetween(0, 100_000).OverridePropertyName("pallet_count");
        _ = RuleFor(q => q.ParcelCount).InclusiveBetween(0, 1_000_000).OverridePropertyName("parcel_count");
    }
}
