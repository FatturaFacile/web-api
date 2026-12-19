// <copyright file="HireCandidateApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="HireCandidateApplicationCommand"/>.</summary>
public sealed class HireCandidateApplicationCommandValidator : AbstractValidator<HireCandidateApplicationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="HireCandidateApplicationCommandValidator"/> class.</summary>
    /// <param name="hr">The lookups of the human resources module.</param>
    public HireCandidateApplicationCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<HireCandidateApplicationCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "work_email", command.WorkEmail, Presence.Optional, 180);
            if (command.WorkEmail.Or(fallback: null) is { } email && !RecruitingEmail.IsValid(email))
            {
                ContractRules.Add(failures, "work_email", "The work email field must be a valid email address.");
            }
        });
        this.CheckLookups<HireCandidateApplicationCommand>((command, failures, cancellationToken) => hr.EmployeeAsync(failures, "manager_id", command.ManagerId, cancellationToken));
    }
}
