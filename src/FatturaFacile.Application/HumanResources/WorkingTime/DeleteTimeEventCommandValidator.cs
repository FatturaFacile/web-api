// <copyright file="DeleteTimeEventCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Validates <see cref="DeleteTimeEventCommand"/>.</summary>
public sealed class DeleteTimeEventCommandValidator : AbstractValidator<DeleteTimeEventCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DeleteTimeEventCommandValidator"/> class.</summary>
    public DeleteTimeEventCommandValidator()
    {
        this.Check<DeleteTimeEventCommand>((command, failures) => TimeValidation.CheckReason(failures, command.Reason, Presence.Required));
    }
}
