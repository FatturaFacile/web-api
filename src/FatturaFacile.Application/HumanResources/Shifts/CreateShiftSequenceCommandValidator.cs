// <copyright file="CreateShiftSequenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="CreateShiftSequenceCommand"/>.</summary>
public sealed class CreateShiftSequenceCommandValidator : AbstractValidator<CreateShiftSequenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateShiftSequenceCommandValidator"/> class.</summary>
    /// <param name="references">The reference rules.</param>
    public CreateShiftSequenceCommandValidator(ShiftReferences references)
    {
        ArgumentNullException.ThrowIfNull(references);
        this.Check<CreateShiftSequenceCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 120);
            ContractRules.OneOf(failures, "pattern", command.Pattern, Presence.Required, ShiftSequencePatterns.All);
            if (!command.Steps.HasValue)
            {
                ContractRules.Add(failures, "steps", "The steps field must be present.");
            }
            else if (command.Steps.Value is not { } steps)
            {
                ContractRules.Add(failures, "steps", "The steps field must be an array.");
            }
            else if (steps.Count > ShiftValidation.MaximumSteps)
            {
                ContractRules.Add(failures, "steps", string.Create(CultureInfo.InvariantCulture, $"The steps field must not have more than {ShiftValidation.MaximumSteps} items."));
            }

            _ = ContractRules.Filled(failures, "skip_holidays", command.SkipHolidays, Presence.RequiredWhenSent);
            _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.RequiredWhenSent);
        });
        this.CheckLookups<CreateShiftSequenceCommand>((command, failures, cancellationToken) => references.StepsAsync(failures, "steps", command.Steps, cancellationToken));
    }
}
