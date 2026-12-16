// <copyright file="CreateInsuranceCoverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Validates <see cref="CreateInsuranceCoverCommand"/>.</summary>
public sealed class CreateInsuranceCoverCommandValidator : AbstractValidator<CreateInsuranceCoverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateInsuranceCoverCommandValidator"/> class.</summary>
    public CreateInsuranceCoverCommandValidator()
    {
        this.Check((command, failures) => InsuranceCoverRules.Check(failures, command, Presence.Required));
    }
}
