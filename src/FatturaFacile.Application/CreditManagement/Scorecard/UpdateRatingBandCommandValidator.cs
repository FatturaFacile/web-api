// <copyright file="UpdateRatingBandCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Validates <see cref="UpdateRatingBandCommand"/>.</summary>
public sealed class UpdateRatingBandCommandValidator : AbstractValidator<UpdateRatingBandCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRatingBandCommandValidator"/> class.</summary>
    public UpdateRatingBandCommandValidator()
    {
        this.Check((command, failures) => RatingBandRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
