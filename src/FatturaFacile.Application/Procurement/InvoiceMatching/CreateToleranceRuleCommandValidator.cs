// <copyright file="CreateToleranceRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="CreateToleranceRuleCommand"/>.
/// </summary>
public sealed class CreateToleranceRuleCommandValidator : ToleranceRuleValidator<CreateToleranceRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateToleranceRuleCommandValidator"/> class.
    /// </summary>
    public CreateToleranceRuleCommandValidator()
        : base(command => command.Input)
    {
    }
}
