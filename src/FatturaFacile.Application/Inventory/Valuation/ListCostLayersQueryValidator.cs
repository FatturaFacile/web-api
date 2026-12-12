// <copyright file="ListCostLayersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Validates <see cref="ListCostLayersQuery"/> (the legacy inline rules: "per_page" from 1 to 200).
/// </summary>
public sealed class ListCostLayersQueryValidator : AbstractValidator<ListCostLayersQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListCostLayersQueryValidator"/> class.
    /// </summary>
    public ListCostLayersQueryValidator()
    {
        this.BetweenInt(q => q.PerPage.Value, "per_page", 1, ListCostLayersQuery.MaxPerPage);
        this.BetweenInt(q => q.Page.Value, "page", 1, int.MaxValue);
    }
}
