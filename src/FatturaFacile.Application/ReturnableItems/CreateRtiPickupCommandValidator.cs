// <copyright file="CreateRtiPickupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a pickup request.</summary>
public sealed class CreateRtiPickupCommandValidator : AbstractValidator<CreateRtiPickupCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRtiPickupCommandValidator"/> class.</summary>
    public CreateRtiPickupCommandValidator()
    {
        _ = RuleFor(c => c.Input.CounterpartyType).NotEmpty().Must(v => RtiVocabulary.CounterpartyTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("counterparty_type");
        _ = RuleFor(c => c.Input.CounterpartyId).NotNull().OverridePropertyName("counterparty_id");
        _ = RuleFor(c => c.Input.RequestedPickupDate).NotNull().OverridePropertyName("requested_pickup_date");
        _ = RuleFor(c => c.Input.PreferredTimeWindow).MaximumLength(40).OverridePropertyName("preferred_time_window");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
