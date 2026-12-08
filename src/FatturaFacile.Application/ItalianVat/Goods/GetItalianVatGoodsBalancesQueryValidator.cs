// <copyright file="GetItalianVatGoodsBalancesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Validates <see cref="GetItalianVatGoodsBalancesQuery"/>.
/// </summary>
public sealed class GetItalianVatGoodsBalancesQueryValidator : AbstractValidator<GetItalianVatGoodsBalancesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetItalianVatGoodsBalancesQueryValidator"/> class.
    /// </summary>
    public GetItalianVatGoodsBalancesQueryValidator()
    {
        _ = RuleFor(q => q.To)
            .Must((query, to) => query.From is not { } from || to is not { } end || end >= from)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
