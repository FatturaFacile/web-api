// <copyright file="CreateSpcCharacteristicCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Validates <see cref="CreateSpcCharacteristicCommand"/>.</summary>
public sealed class CreateSpcCharacteristicCommandValidator : AbstractValidator<CreateSpcCharacteristicCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateSpcCharacteristicCommandValidator"/> class.</summary>
    /// <param name="rules">The characteristic rules.</param>
    public CreateSpcCharacteristicCommandValidator(SpcCharacteristicRules rules)
    {
        this.Check((command, failures) => SpcCharacteristicRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
