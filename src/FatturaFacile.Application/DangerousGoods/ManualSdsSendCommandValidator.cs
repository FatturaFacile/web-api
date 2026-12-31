// <copyright file="ManualSdsSendCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates a manual send.</summary>
public sealed class ManualSdsSendCommandValidator : AbstractValidator<ManualSdsSendCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ManualSdsSendCommandValidator"/> class.</summary>
    public ManualSdsSendCommandValidator()
    {
        _ = RuleFor(c => c.CustomerId).NotNull().OverridePropertyName("customer_id").WithMessage("The customer id field is required.");
        _ = RuleFor(c => c.ProductId).NotNull().OverridePropertyName("product_id").WithMessage("The product id field is required.");
        _ = RuleFor(c => c.Language).Must(l => l is null || AdrValues.Languages.Contains(l, StringComparer.Ordinal)).OverridePropertyName("language").WithMessage("The selected language is invalid.");
    }
}
