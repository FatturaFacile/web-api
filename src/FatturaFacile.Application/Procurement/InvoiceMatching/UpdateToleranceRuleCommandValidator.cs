// <copyright file="UpdateToleranceRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="UpdateToleranceRuleCommand"/>.
/// </summary>
public sealed class UpdateToleranceRuleCommandValidator : ToleranceRuleValidator<UpdateToleranceRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateToleranceRuleCommandValidator"/> class.
    /// </summary>
    public UpdateToleranceRuleCommandValidator()
        : base(command => command.Input)
    {
    }
}
