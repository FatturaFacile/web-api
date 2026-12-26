// <copyright file="SeedWorkflowHolidaysCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Rules of <see cref="SeedWorkflowHolidaysCommand"/>.</summary>
public sealed class SeedWorkflowHolidaysCommandValidator : AbstractValidator<SeedWorkflowHolidaysCommand>
{
    private static readonly string[] Countries = ["CH", "IT", "ch", "it"];

    /// <summary>Initializes a new instance of the <see cref="SeedWorkflowHolidaysCommandValidator"/> class.</summary>
    public SeedWorkflowHolidaysCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "country", command.Country, Presence.Required, Countries);
            if (command.Year.Value is not (>= 2000 and <= 2100))
            {
                ContractRules.Add(failures, "year", "The year field must be between 2000 and 2100.");
            }

            if (command.Canton.Value is { } canton && (canton.Length != 2 || !canton.All(char.IsAsciiLetter)))
            {
                ContractRules.Add(failures, "canton", "The canton field must be 2 letters.");
            }

            ContractRules.Text(failures, "patron_saint", command.PatronSaint, Presence.Optional, 20);
        });
    }
}
