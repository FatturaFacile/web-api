// <copyright file="CreateBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Validates <see cref="CreateBookingCommand"/>.</summary>
public sealed class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBookingCommandValidator"/> class.</summary>
    public CreateBookingCommandValidator()
    {
        _ = RuleFor(x => x.ResourceId).NotEmpty().OverridePropertyName("resource_id");
        _ = RuleFor(x => x.StartsAt).NotNull().OverridePropertyName("starts_at");
        _ = RuleFor(x => x.EndsAt).NotNull().OverridePropertyName("ends_at");
        _ = RuleFor(x => x.EndsAt)
            .Must((command, end) => BookingClock.ToUtc(end!.Value) > BookingClock.ToUtc(command.StartsAt!.Value))
            .When(x => x.StartsAt is not null && x.EndsAt is not null)
            .WithMessage("The end must be after the start.")
            .OverridePropertyName("ends_at");
        _ = RuleFor(x => x.Title).MaximumLength(255).OverridePropertyName("title");
    }
}
