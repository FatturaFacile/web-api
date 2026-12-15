// <copyright file="SimulateRemittanceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Validates <see cref="SimulateRemittanceQuery"/>.</summary>
public sealed class SimulateRemittanceQueryValidator : AbstractValidator<SimulateRemittanceQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateRemittanceQueryValidator"/> class.</summary>
    public SimulateRemittanceQueryValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new RemittanceInputValidator()).OverridePropertyName(string.Empty);
    }
}
