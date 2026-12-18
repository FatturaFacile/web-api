// <copyright file="UpdateLeaveTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="UpdateLeaveTypeCommand"/>.</summary>
public sealed class UpdateLeaveTypeCommandValidator : AbstractValidator<UpdateLeaveTypeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateLeaveTypeCommandValidator"/> class.</summary>
    public UpdateLeaveTypeCommandValidator()
    {
        this.Check<UpdateLeaveTypeCommand>((command, failures) => LeaveValidation.Check(failures, command, creating: false));
    }
}
