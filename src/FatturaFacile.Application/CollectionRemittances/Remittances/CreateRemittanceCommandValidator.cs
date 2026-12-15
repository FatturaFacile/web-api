// <copyright file="CreateRemittanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Validates <see cref="CreateRemittanceCommand"/>.</summary>
public sealed class CreateRemittanceCommandValidator : AbstractValidator<CreateRemittanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRemittanceCommandValidator"/> class.</summary>
    public CreateRemittanceCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new RemittanceInputValidator()).OverridePropertyName(string.Empty);
    }
}
