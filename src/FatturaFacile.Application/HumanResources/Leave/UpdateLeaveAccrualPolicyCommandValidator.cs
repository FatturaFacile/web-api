// <copyright file="UpdateLeaveAccrualPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="UpdateLeaveAccrualPolicyCommand"/>.</summary>
public sealed class UpdateLeaveAccrualPolicyCommandValidator : AbstractValidator<UpdateLeaveAccrualPolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateLeaveAccrualPolicyCommandValidator"/> class.</summary>
    public UpdateLeaveAccrualPolicyCommandValidator()
    {
        this.Check<UpdateLeaveAccrualPolicyCommand>((command, failures) => LeaveValidation.Check(failures, command, creating: false));
    }
}
