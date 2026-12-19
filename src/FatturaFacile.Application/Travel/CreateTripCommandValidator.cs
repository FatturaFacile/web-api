// <copyright file="CreateTripCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="CreateTripCommand"/>.</summary>
public sealed class CreateTripCommandValidator : AbstractValidator<CreateTripCommand>
{
    private const int MaxPurpose = 500;
    private const int MaxCity = 120;

    /// <summary>Initializes a new instance of the <see cref="CreateTripCommandValidator"/> class.</summary>
    public CreateTripCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Purpose))
            {
                context.AddFailure("purpose", "The purpose field is required.");
            }
            else if (command.Purpose.Length > MaxPurpose)
            {
                context.AddFailure("purpose", "The purpose field must not be greater than 500 characters.");
            }

            if (string.IsNullOrWhiteSpace(command.DestinationCity))
            {
                context.AddFailure("destination_city", "The destination city field is required.");
            }
            else if (command.DestinationCity.Length > MaxCity)
            {
                context.AddFailure("destination_city", "The destination city field must not be greater than 120 characters.");
            }

            if (string.IsNullOrWhiteSpace(command.DestinationCountry))
            {
                context.AddFailure("destination_country", "The destination country field is required.");
            }
            else if (!TravelRules.IsCountryCode(command.DestinationCountry))
            {
                context.AddFailure("destination_country", "The destination country field must be 2 letters.");
            }

            if (command.StartDate is null)
            {
                context.AddFailure("start_date", "The start date field is required.");
            }

            if (command.EndDate is null)
            {
                context.AddFailure("end_date", "The end date field is required.");
            }
            else if (command.StartDate is { } start && command.EndDate < start)
            {
                context.AddFailure("end_date", "The end date field must be a date after or equal to start date.");
            }

            Time(command.DepartureTime, "departure_time", "departure time", context);
            Time(command.ReturnTime, "return_time", "return time", context);
            if (ReturnsBeforeDeparting(command))
            {
                context.AddFailure("return_time", "The return time must be after the departure time.");
            }

            if (command.Currency is { } currency && !TravelRules.Currencies.Contains(currency, StringComparer.Ordinal))
            {
                context.AddFailure("currency", "The selected currency is invalid.");
            }

            if (command.RateJurisdiction is { } jurisdiction && !TravelRules.IsJurisdiction(jurisdiction))
            {
                context.AddFailure("rate_jurisdiction", "The selected rate jurisdiction is invalid.");
            }

            Money(command.EstimatedBudget, "estimated_budget", "estimated budget", context);
            Money(command.AdvanceAmount, "advance_amount", "advance amount", context);
        });
    }

    private static bool ReturnsBeforeDeparting(CreateTripCommand command)
    {
        var oneDay = command.StartDate is { } first && first == command.EndDate;
        var hasTimes = !string.IsNullOrEmpty(command.DepartureTime) && !string.IsNullOrEmpty(command.ReturnTime);
        return oneDay && hasTimes && string.CompareOrdinal(command.ReturnTime, command.DepartureTime) <= 0;
    }

    private static void Time(string? value, string field, string label, FluentValidation.ValidationContext<CreateTripCommand> context)
    {
        if (!string.IsNullOrEmpty(value) && !TravelRules.IsTime(value))
        {
            context.AddFailure(field, $"The {label} field must match the format H:i.");
        }
    }

    private static void Money(decimal? value, string field, string label, FluentValidation.ValidationContext<CreateTripCommand> context)
    {
        if (value is < 0 or > TravelRules.MaxMoney)
        {
            context.AddFailure(field, $"The {label} field must be between 0 and 999999999999.");
        }
    }
}
