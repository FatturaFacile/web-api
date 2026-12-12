// <copyright file="UpdateF24DelegationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="UpdateF24DelegationCommand"/>.</summary>
public sealed class UpdateF24DelegationCommandValidator : AbstractValidator<UpdateF24DelegationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateF24DelegationCommandValidator"/> class.</summary>
    public UpdateF24DelegationCommandValidator()
    {
        this.Check((command, failures) => F24DelegationInputRules.Check(command.Input, failures));
    }
}
