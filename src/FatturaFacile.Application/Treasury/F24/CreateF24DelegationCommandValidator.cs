// <copyright file="CreateF24DelegationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="CreateF24DelegationCommand"/>.</summary>
public sealed class CreateF24DelegationCommandValidator : AbstractValidator<CreateF24DelegationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateF24DelegationCommandValidator"/> class.</summary>
    public CreateF24DelegationCommandValidator()
    {
        this.Check((command, failures) => F24DelegationInputRules.Check(command.Input, failures));
    }
}
