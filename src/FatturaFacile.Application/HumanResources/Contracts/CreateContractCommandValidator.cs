// <copyright file="CreateContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Validates <see cref="CreateContractCommand"/>.</summary>
public sealed class CreateContractCommandValidator : AbstractValidator<CreateContractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateContractCommandValidator"/> class.</summary>
    /// <param name="references">The reference rules.</param>
    public CreateContractCommandValidator(ContractReferences references)
    {
        ArgumentNullException.ThrowIfNull(references);
        this.Check<CreateContractCommand>((command, failures) => ContractValidation.Check(failures, command));
        this.CheckLookups<CreateContractCommand>(references.CheckAsync);
    }
}
