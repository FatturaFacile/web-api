// <copyright file="CreateInsurancePolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Validates <see cref="CreateInsurancePolicyCommand"/>.</summary>
public sealed class CreateInsurancePolicyCommandValidator : AbstractValidator<CreateInsurancePolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateInsurancePolicyCommandValidator"/> class.</summary>
    public CreateInsurancePolicyCommandValidator()
    {
        this.Check((command, failures) => InsurancePolicyRules.Check(failures, command, Presence.Required));
    }
}
