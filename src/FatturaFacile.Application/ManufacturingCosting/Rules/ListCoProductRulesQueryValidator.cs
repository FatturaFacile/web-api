// <copyright file="ListCoProductRulesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Validates <see cref="ListCoProductRulesQuery"/>.</summary>
public sealed class ListCoProductRulesQueryValidator : AbstractValidator<ListCoProductRulesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCoProductRulesQueryValidator"/> class.</summary>
    public ListCoProductRulesQueryValidator()
    {
        this.Check((query, failures) => QueryRules.Uuid(failures, "bom_id", query.BomId));
    }
}
