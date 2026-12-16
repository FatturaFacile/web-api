// <copyright file="CreateContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Validates <see cref="CreateContractCommand"/>.</summary>
public sealed class CreateContractCommandValidator : AbstractValidator<CreateContractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateContractCommandValidator"/> class.</summary>
    public CreateContractCommandValidator()
    {
        this.Check((command, failures) => FxContractRules.Check(failures, command, Presence.Required));
    }
}
