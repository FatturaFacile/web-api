// <copyright file="UpdateContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Validates <see cref="UpdateContractCommand"/>.</summary>
public sealed class UpdateContractCommandValidator : AbstractValidator<UpdateContractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateContractCommandValidator"/> class.</summary>
    public UpdateContractCommandValidator()
    {
        this.Check<UpdateContractCommand>((command, failures) => ContractValidation.Check(failures, command));
    }
}
