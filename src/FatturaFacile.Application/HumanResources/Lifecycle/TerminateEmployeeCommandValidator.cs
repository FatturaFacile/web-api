// <copyright file="TerminateEmployeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Validates <see cref="TerminateEmployeeCommand"/>.</summary>
public sealed class TerminateEmployeeCommandValidator : AbstractValidator<TerminateEmployeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TerminateEmployeeCommandValidator"/> class.</summary>
    public TerminateEmployeeCommandValidator()
    {
        this.Check<TerminateEmployeeCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "termination_date", command.TerminationDate, Presence.Required);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
            ContractRules.OneOf(failures, "terminated_by", command.TerminatedBy, Presence.Optional, ["employer", "employee"]);

            // Offboarding templates are not available yet, so no identifier can name one.
            if (command.OffboardingTemplateId.Or(fallback: null) is not null)
            {
                ContractRules.Add(failures, "offboarding_template_id", "The selected offboarding template id is invalid.");
            }
        });
    }
}
