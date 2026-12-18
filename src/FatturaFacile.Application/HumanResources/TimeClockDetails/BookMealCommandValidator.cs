// <copyright file="BookMealCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>Validates <see cref="BookMealCommand"/>.</summary>
public sealed class BookMealCommandValidator : AbstractValidator<BookMealCommand>
{
    /// <summary>Initializes a new instance of the <see cref="BookMealCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public BookMealCommandValidator(TimeProvider clock)
    {
        this.Check<BookMealCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "meal_type", command.MealType, Presence.Required, 30);
            _ = TimeValidation.Instant(failures, "occurred_at", command.OccurredAt, Presence.Optional, clock, refuseFuture: true);
            ContractRules.OneOf(failures, "source", command.Source, Presence.Optional, ClockSources.All);
            ContractRules.Text(failures, "note", command.Note, Presence.Optional, 1000);
        });
    }
}
