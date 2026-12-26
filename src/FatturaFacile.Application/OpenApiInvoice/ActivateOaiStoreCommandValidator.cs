// <copyright file="ActivateOaiStoreCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="ActivateOaiStoreCommand"/>.</summary>
public sealed class ActivateOaiStoreCommandValidator : AbstractValidator<ActivateOaiStoreCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ActivateOaiStoreCommandValidator"/> class.</summary>
    public ActivateOaiStoreCommandValidator()
    {
        _ = RuleFor(c => c.StoreId).NotEmpty().MaximumLength(80).OverridePropertyName("store_id");
        _ = RuleFor(c => c.Years).InclusiveBetween(1, 10).OverridePropertyName("years");
    }
}
