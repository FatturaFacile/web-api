// <copyright file="DisqualifyCrmLeadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Validates <see cref="DisqualifyCrmLeadCommand"/>.</summary>
public sealed class DisqualifyCrmLeadCommandValidator : AbstractValidator<DisqualifyCrmLeadCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DisqualifyCrmLeadCommandValidator"/> class.</summary>
    public DisqualifyCrmLeadCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(255);
    }
}
