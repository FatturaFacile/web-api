// <copyright file="ListGiftCardsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="ListGiftCardsQuery"/>.</summary>
public sealed class ListGiftCardsQueryValidator : AbstractValidator<ListGiftCardsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListGiftCardsQueryValidator"/> class.</summary>
    public ListGiftCardsQueryValidator()
    {
        _ = RuleFor(q => q.Status).MaximumLength(30).OverridePropertyName("status");
        _ = RuleFor(q => q.Type).MaximumLength(30).OverridePropertyName("type");
    }
}
