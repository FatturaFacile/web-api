// <copyright file="UpdatePolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Validates <see cref="UpdatePolicyCommand"/>.</summary>
public sealed class UpdatePolicyCommandValidator : AbstractValidator<UpdatePolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdatePolicyCommandValidator"/> class.</summary>
    public UpdatePolicyCommandValidator()
    {
        this.Check((command, failures) => PolicyRules.Check(failures, command));
    }
}
