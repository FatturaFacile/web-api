// <copyright file="UpdateInsurancePolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Validates <see cref="UpdateInsurancePolicyCommand"/>.</summary>
public sealed class UpdateInsurancePolicyCommandValidator : AbstractValidator<UpdateInsurancePolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateInsurancePolicyCommandValidator"/> class.</summary>
    public UpdateInsurancePolicyCommandValidator()
    {
        this.Check((command, failures) => InsurancePolicyRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
