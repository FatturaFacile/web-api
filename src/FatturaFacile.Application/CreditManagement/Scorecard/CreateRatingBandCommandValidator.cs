// <copyright file="CreateRatingBandCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Validates <see cref="CreateRatingBandCommand"/>.</summary>
public sealed class CreateRatingBandCommandValidator : AbstractValidator<CreateRatingBandCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRatingBandCommandValidator"/> class.</summary>
    public CreateRatingBandCommandValidator()
    {
        this.Check((command, failures) => RatingBandRules.Check(failures, command, Presence.Required));
    }
}
