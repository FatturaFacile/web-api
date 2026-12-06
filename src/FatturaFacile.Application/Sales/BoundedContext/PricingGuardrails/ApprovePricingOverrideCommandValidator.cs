// <copyright file="ApprovePricingOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// Validates <see cref="ApprovePricingOverrideCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class ApprovePricingOverrideCommandValidator : AbstractValidator<ApprovePricingOverrideCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovePricingOverrideCommandValidator"/> class.
    /// </summary>
    public ApprovePricingOverrideCommandValidator()
    {
        this.OptionalText(c => c.Reason.Value, "reason", 500);
    }
}
