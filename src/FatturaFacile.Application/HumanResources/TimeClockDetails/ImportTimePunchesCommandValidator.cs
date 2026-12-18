// <copyright file="ImportTimePunchesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>Validates <see cref="ImportTimePunchesCommand"/>.</summary>
public sealed class ImportTimePunchesCommandValidator : AbstractValidator<ImportTimePunchesCommand>
{
    /// <summary>The most punches of a batch.</summary>
    public const int MaximumPunches = 5000;

    private static readonly string[] Sources = [ClockSources.Badge, ClockSources.Terminal];

    private static readonly string[] PunchTypes = [.. ClockEventTypes.All, PunchInput.MealPunch];

    /// <summary>Initializes a new instance of the <see cref="ImportTimePunchesCommandValidator"/> class.</summary>
    public ImportTimePunchesCommandValidator()
    {
        this.Check<ImportTimePunchesCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "reader_id", command.ReaderId, Presence.Required, 120);
            ContractRules.OneOf(failures, "source", command.Source, Presence.Optional, Sources);
            var punches = command.Punches.Or(fallback: null);
            if (punches is null)
            {
                ContractRules.Add(failures, "punches", "The punches field is required.");
                return;
            }

            if (punches.Count is 0 or > MaximumPunches)
            {
                ContractRules.Add(failures, "punches", punches.Count == 0 ? "The punches field must have at least 1 items." : $"The punches field must not have more than {MaximumPunches} items.");
                return;
            }

            for (var index = 0; index < punches.Count; index++)
            {
                CheckPunch(failures, punches[index], string.Create(CultureInfo.InvariantCulture, $"punches.{index}."));
            }
        });
    }

    private static void CheckPunch(ICollection<FluentValidation.Results.ValidationFailure> failures, PunchInput punch, string prefix)
    {
        ContractRules.Text(failures, prefix + "external_id", punch.ExternalId, Presence.Required, 190);
        ContractRules.Text(failures, prefix + "badge_code", punch.BadgeCode, Presence.Optional, 120);
        _ = ContractRules.Filled(failures, prefix + "employee_id", punch.EmployeeId, Presence.Optional);
        if (punch.EmployeeId.Or(fallback: null) is null && string.IsNullOrWhiteSpace(punch.BadgeCode.Or(fallback: null)))
        {
            ContractRules.Add(failures, prefix + "badge_code", $"The {ContractRules.Label(prefix + "badge_code")} field is required when {ContractRules.Label(prefix + "employee_id")} is not present.");
        }

        var text = punch.OccurredAt.Or(fallback: null);
        if (string.IsNullOrWhiteSpace(text))
        {
            ContractRules.Add(failures, prefix + "occurred_at", $"The {ContractRules.Label(prefix + "occurred_at")} field is required.");
        }
        else if (!TimeClock.TryParse(text, out _))
        {
            ContractRules.Add(failures, prefix + "occurred_at", $"The {ContractRules.Label(prefix + "occurred_at")} field must be a valid date.");
        }

        ContractRules.OneOf(failures, prefix + "punch_type", punch.PunchType, Presence.Required, PunchTypes);
        ContractRules.Text(failures, prefix + "meal_type", punch.MealType, Presence.Optional, 30);
    }
}
