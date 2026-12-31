// <copyright file="PreviewRetailPromotionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="PreviewRetailPromotionsQuery"/>.</summary>
public sealed class PreviewRetailPromotionsQueryValidator : AbstractValidator<PreviewRetailPromotionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewRetailPromotionsQueryValidator"/> class.</summary>
    public PreviewRetailPromotionsQueryValidator()
    {
        _ = RuleFor(q => q.Items).NotEmpty().Must(i => i!.Count <= 500).When(q => q.Items is not null, ApplyConditionTo.CurrentValidator).OverridePropertyName("items");
        _ = RuleForEach(q => q.Items).NotNull().SetValidator(new RetailTicketItemInputValidator()).OverridePropertyName("items");
    }
}
