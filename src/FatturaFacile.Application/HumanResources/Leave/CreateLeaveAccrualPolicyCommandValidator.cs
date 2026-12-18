// <copyright file="CreateLeaveAccrualPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="CreateLeaveAccrualPolicyCommand"/>.</summary>
public sealed class CreateLeaveAccrualPolicyCommandValidator : AbstractValidator<CreateLeaveAccrualPolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateLeaveAccrualPolicyCommandValidator"/> class.</summary>
    public CreateLeaveAccrualPolicyCommandValidator()
    {
        this.Check<CreateLeaveAccrualPolicyCommand>((command, failures) => LeaveValidation.Check(failures, command, creating: true));
    }
}
