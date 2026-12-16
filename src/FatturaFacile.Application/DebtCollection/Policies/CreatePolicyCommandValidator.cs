// <copyright file="CreatePolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Validates <see cref="CreatePolicyCommand"/>.</summary>
public sealed class CreatePolicyCommandValidator : AbstractValidator<CreatePolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePolicyCommandValidator"/> class.</summary>
    public CreatePolicyCommandValidator()
    {
        this.Check((command, failures) => PolicyRules.Check(failures, command));
    }
}
