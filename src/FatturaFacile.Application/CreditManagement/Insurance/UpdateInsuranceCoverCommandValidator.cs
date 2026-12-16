// <copyright file="UpdateInsuranceCoverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Validates <see cref="UpdateInsuranceCoverCommand"/>.</summary>
public sealed class UpdateInsuranceCoverCommandValidator : AbstractValidator<UpdateInsuranceCoverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateInsuranceCoverCommandValidator"/> class.</summary>
    public UpdateInsuranceCoverCommandValidator()
    {
        this.Check((command, failures) => InsuranceCoverRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
