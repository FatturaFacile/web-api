// <copyright file="CreateJobOpeningCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="CreateJobOpeningCommand"/>.</summary>
public sealed class CreateJobOpeningCommandValidator : AbstractValidator<CreateJobOpeningCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateJobOpeningCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public CreateJobOpeningCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<CreateJobOpeningCommand>((command, failures) => JobOpeningInputRules.Check(failures, command.Input, Presence.Required));
        this.CheckLookups<CreateJobOpeningCommand>((command, failures, cancellationToken) => hr.PositionAsync(failures, "position_id", command.Input.PositionId, cancellationToken));
    }
}
