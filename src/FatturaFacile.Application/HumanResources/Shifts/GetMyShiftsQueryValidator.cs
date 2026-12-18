// <copyright file="GetMyShiftsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="GetMyShiftsQuery"/>.</summary>
public sealed class GetMyShiftsQueryValidator : AbstractValidator<GetMyShiftsQuery>
{
    /// <summary>The longest period, in days.</summary>
    public const int MaximumDays = 366;

    /// <summary>Initializes a new instance of the <see cref="GetMyShiftsQueryValidator"/> class.</summary>
    public GetMyShiftsQueryValidator()
    {
        this.Check<GetMyShiftsQuery>((query, failures) =>
        {
            var hasFrom = query.From is not null;
            var hasTo = query.To is not null;
            if (!hasFrom)
            {
                ContractRules.Add(failures, "from", "The from field is required.");
            }

            if (!hasTo)
            {
                ContractRules.Add(failures, "to", "The to field is required.");
            }

            if (hasFrom && hasTo && query.To < query.From)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
            else if (hasFrom && hasTo && query.To!.Value.DayNumber - query.From!.Value.DayNumber > MaximumDays)
            {
                ContractRules.Add(failures, "to", "The to field must be a date before or equal to one year after from.");
            }
        });
    }
}
