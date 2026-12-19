// <copyright file="StartOffboardingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Validates <see cref="StartOffboardingCommand"/>.</summary>
public sealed class StartOffboardingCommandValidator : AbstractValidator<StartOffboardingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartOffboardingCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="templates">The templates.</param>
    public StartOffboardingCommandValidator(HrReferences hr, IRepository<OnboardingTemplate> templates)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(templates);
        this.Check<StartOffboardingCommand>((command, failures) => _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required));
        this.CheckLookups<StartOffboardingCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            if (command.TemplateId.Or(fallback: null) is { } templateId && !await templates.AnyAsync(x => x.Id == templateId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "template_id", "The selected template id is invalid.");
            }
        });
    }
}
