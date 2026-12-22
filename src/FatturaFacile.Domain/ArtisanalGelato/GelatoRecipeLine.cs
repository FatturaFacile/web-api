// <copyright file="GelatoRecipeLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A line of a <see cref="GelatoBalancedRecipe"/> referencing either a raw ingredient or a sub-recipe ("gelato_recipe_lines").
/// </summary>
public sealed class GelatoRecipeLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the owning recipe identifier.</summary>
    public Guid RecipeId { get; set; }

    /// <summary>Gets or sets the ingredient identifier, if this line uses a raw ingredient.</summary>
    public Guid? IngredientId { get; set; }

    /// <summary>Gets or sets the sub-recipe identifier, if this line uses a sub-recipe.</summary>
    public Guid? SubRecipeId { get; set; }

    /// <summary>Gets or sets the weight in grams.</summary>
    public decimal Grams { get; set; }

    /// <summary>Gets or sets the display/sort position.</summary>
    public int Position { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
