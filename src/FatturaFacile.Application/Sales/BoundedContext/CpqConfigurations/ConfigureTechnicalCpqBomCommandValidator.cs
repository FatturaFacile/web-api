// <copyright file="ConfigureTechnicalCpqBomCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;

/// <summary>
/// Validates <see cref="ConfigureTechnicalCpqBomCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class ConfigureTechnicalCpqBomCommandValidator : AbstractValidator<ConfigureTechnicalCpqBomCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureTechnicalCpqBomCommandValidator"/> class.
    /// </summary>
    public ConfigureTechnicalCpqBomCommandValidator()
    {
        this.OptionalText(c => c.ConfigurationCode.Value, "configuration_code", 40);
        this.RequiredText(c => c.ProductFamily.Value, "product_family", 120);
        this.OptionalNumber(c => c.DiscountPct.Value, "discount_pct", min: 0m, max: 50m);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
    }
}
