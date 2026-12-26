// <copyright file="CreateWorkflowHolidayCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Rules of <see cref="CreateWorkflowHolidayCommand"/>.</summary>
public sealed class CreateWorkflowHolidayCommandValidator : AbstractValidator<CreateWorkflowHolidayCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowHolidayCommandValidator"/> class.</summary>
    public CreateWorkflowHolidayCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.HolidayDate.Value is null)
            {
                ContractRules.Add(failures, "holiday_date", "The holiday date field is required.");
            }

            ContractRules.Text(failures, "name", command.Name, Presence.Required, 150);
            ContractRules.OneOf(failures, "holiday_type", command.HolidayType, Presence.Optional, WorkflowHolidayTypes.All);
            ContractRules.Text(failures, "region", command.Region, Presence.Optional, 10);
        });
    }
}
