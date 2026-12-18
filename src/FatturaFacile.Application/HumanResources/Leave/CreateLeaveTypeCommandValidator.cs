// <copyright file="CreateLeaveTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="CreateLeaveTypeCommand"/>.</summary>
public sealed class CreateLeaveTypeCommandValidator : AbstractValidator<CreateLeaveTypeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateLeaveTypeCommandValidator"/> class.</summary>
    public CreateLeaveTypeCommandValidator()
    {
        this.Check<CreateLeaveTypeCommand>((command, failures) => LeaveValidation.Check(failures, command, creating: true));
    }
}
