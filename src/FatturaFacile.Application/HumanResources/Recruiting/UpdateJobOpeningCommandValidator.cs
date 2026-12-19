// <copyright file="UpdateJobOpeningCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="UpdateJobOpeningCommand"/>.</summary>
public sealed class UpdateJobOpeningCommandValidator : AbstractValidator<UpdateJobOpeningCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateJobOpeningCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public UpdateJobOpeningCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<UpdateJobOpeningCommand>((command, failures) => JobOpeningInputRules.Check(failures, command.Input, Presence.RequiredWhenSent));
        this.CheckLookups<UpdateJobOpeningCommand>((command, failures, cancellationToken) => hr.PositionAsync(failures, "position_id", command.Input.PositionId, cancellationToken));
    }
}
