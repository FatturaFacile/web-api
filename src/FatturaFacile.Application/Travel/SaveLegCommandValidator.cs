// <copyright file="SaveLegCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="SaveLegCommand"/>.</summary>
public sealed class SaveLegCommandValidator : AbstractValidator<SaveLegCommand>
{
    private const int MaxSequence = 999;
    private const int MaxLocation = 150;
    private const int MaxReference = 60;
    private const int MaxNotes = 2000;

    /// <summary>Initializes a new instance of the <see cref="SaveLegCommandValidator"/> class.</summary>
    public SaveLegCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.LegType))
            {
                context.AddFailure("leg_type", "The leg type field is required.");
            }
            else if (!TravelLegTypes.All.Contains(command.LegType, StringComparer.Ordinal))
            {
                context.AddFailure("leg_type", "The selected leg type is invalid.");
            }

            if (command.Sequence is < 1 or > MaxSequence)
            {
                context.AddFailure("sequence", "The sequence field must be between 1 and 999.");
            }

            Text(command.FromLocation, MaxLocation, "from_location", "from location", context);
            if (string.IsNullOrWhiteSpace(command.ToLocation))
            {
                context.AddFailure("to_location", "The to location field is required.");
            }
            else
            {
                Text(command.ToLocation, MaxLocation, "to_location", "to location", context);
            }

            if (command.DepartsAt is { } departs && command.ArrivesAt is { } arrives && arrives < departs)
            {
                context.AddFailure("arrives_at", "The arrives at field must be a date after or equal to departs at.");
            }

            Text(command.Provider, MaxLocation, "provider", "provider", context);
            Text(command.BookingReference, MaxReference, "booking_reference", "booking reference", context);
            if (command.BookingStatus is { } status && !TravelBookingStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("booking_status", "The selected booking status is invalid.");
            }

            if (command.BookedCost is < 0 or > TravelRules.MaxMoney)
            {
                context.AddFailure("booked_cost", "The booked cost field must be between 0 and 999999999999.");
            }

            if (command.Currency is { } currency && !TravelRules.Currencies.Contains(currency, StringComparer.Ordinal))
            {
                context.AddFailure("currency", "The selected currency is invalid.");
            }

            Text(command.Notes, MaxNotes, "notes", "notes", context);
        });
    }

    private static void Text(string? value, int max, string field, string label, FluentValidation.ValidationContext<SaveLegCommand> context)
    {
        if (value is not null && value.Length > max)
        {
            context.AddFailure(field, $"The {label} field must not be greater than {max.ToString(System.Globalization.CultureInfo.InvariantCulture)} characters.");
        }
    }
}
