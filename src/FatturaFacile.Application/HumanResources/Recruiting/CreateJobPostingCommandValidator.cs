// <copyright file="CreateJobPostingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="CreateJobPostingCommand"/>.</summary>
public sealed class CreateJobPostingCommandValidator : AbstractValidator<CreateJobPostingCommand>
{
    /// <summary>The longest description.</summary>
    public const int MaximumDescription = 20_000;

    /// <summary>Initializes a new instance of the <see cref="CreateJobPostingCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public CreateJobPostingCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<CreateJobPostingCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "title", command.Title, Presence.Required, 180);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, MaximumDescription);
            ContractRules.Text(failures, "location", command.Location, Presence.Optional, 120);
            ContractRules.Text(failures, "employment_type", command.EmploymentType, Presence.RequiredWhenSent, 40);
            ContractRules.OneOf(failures, "status", command.Status, Presence.RequiredWhenSent, JobPostingStatuses.Creatable);
            if (command.OpensOn.Or(fallback: null) is { } opens && command.ClosesOn.Or(fallback: null) is { } closes && closes < opens)
            {
                ContractRules.Add(failures, "closes_on", "The closes on field must be a date after or equal to opens on.");
            }
        });
        this.CheckLookups<CreateJobPostingCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.DepartmentAsync(failures, "department_id", command.DepartmentId, cancellationToken).ConfigureAwait(false);
            await hr.PositionAsync(failures, "position_id", command.PositionId, cancellationToken).ConfigureAwait(false);
        });
    }
}
