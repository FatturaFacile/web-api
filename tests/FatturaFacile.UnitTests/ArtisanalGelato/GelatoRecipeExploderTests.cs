// <copyright file="GelatoRecipeExploderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.ArtisanalGelato;

/// <summary>
/// Unit tests for <see cref="GelatoRecipeExploder"/>.
/// </summary>
public sealed class GelatoRecipeExploderTests
{
    /// <summary>Explodes nested sub-recipes proportionally and aggregates allergens and dietary flags.</summary>
    [Fact]
    public void Explode_NestedSubRecipes_AggregatesWeightsAllergensAndDietary()
    {
        var milkId = Guid.NewGuid();
        var sugarId = Guid.NewGuid();
        var pistachioId = Guid.NewGuid();
        var baseId = Guid.NewGuid();

        var ingredients = new Dictionary<Guid, GelatoExplosionIngredientNode>
        {
            [milkId] = new(milkId, ["milk"], IsVegan: false, IsDefrosted: false, 87m, 4.9m, GelatoSoluteClasses.None),
            [sugarId] = new(sugarId, [], IsVegan: true, IsDefrosted: false, 0m, 100m, GelatoSoluteClasses.Sucrose),
            [pistachioId] = new(pistachioId, ["nuts"], IsVegan: true, IsDefrosted: true, 4m, 7m, GelatoSoluteClasses.None),
        };

        var recipes = new Dictionary<string, GelatoExplosionRecipeNode>(StringComparer.Ordinal)
        {
            [baseId.ToString()] = new(false, [new(milkId, null, 800m), new(sugarId, null, 200m)]),
            ["root"] = new(false, [new(null, baseId, 900m), new(pistachioId, null, 100m)]),
        };

        var result = GelatoRecipeExploder.Explode("root", recipes, ingredients);

        Assert.Equal(3, result.Ingredients.Count);
        Assert.Equal(milkId, result.Ingredients[0].IngredientId);
        Assert.Equal(0.720m, result.Ingredients[0].Grams);
        Assert.Equal(72.00m, result.Ingredients[0].Percent);
        Assert.Equal(["milk", "nuts"], result.Allergens);
        Assert.True(result.GlutenFree);
        Assert.False(result.LactoseFree);
        Assert.False(result.Vegan);
        Assert.True(result.Defrosted);
    }

    /// <summary>Detects cyclic sub-recipe references and throws a rule violation.</summary>
    [Fact]
    public void Explode_Cycle_Throws()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var recipes = new Dictionary<string, GelatoExplosionRecipeNode>(StringComparer.Ordinal)
        {
            [a.ToString()] = new(false, [new(null, b, 100m)]),
            [b.ToString()] = new(false, [new(null, a, 100m)]),
        };

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GelatoRecipeExploder.Explode(a.ToString(), recipes, new Dictionary<Guid, GelatoExplosionIngredientNode>()));
    }

    /// <summary>Refuses nesting deeper than the maximum allowed depth.</summary>
    [Fact]
    public void Explode_TooDeep_Throws()
    {
        var recipes = new Dictionary<string, GelatoExplosionRecipeNode>(StringComparer.Ordinal);
        var ids = Enumerable.Range(0, 10).Select(_ => Guid.NewGuid()).ToList();
        for (var i = 0; i < ids.Count - 1; i++)
        {
            recipes[ids[i].ToString()] = new(false, [new(null, ids[i + 1], 100m)]);
        }

        recipes[ids[^1].ToString()] = new(false, []);

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GelatoRecipeExploder.Explode(ids[0].ToString(), recipes, new Dictionary<Guid, GelatoExplosionIngredientNode>()));
    }
}
