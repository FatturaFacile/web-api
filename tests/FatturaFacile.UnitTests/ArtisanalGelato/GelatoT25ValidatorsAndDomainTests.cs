// <copyright file="GelatoT25ValidatorsAndDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Application.ArtisanalGelato.Showcase;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.UnitTests.ArtisanalGelato;

/// <summary>
/// Unit tests for T2-5 domain catalogs, scale adapter, and FluentValidation validators.
/// </summary>
public sealed class GelatoT25ValidatorsAndDomainTests
{
    /// <summary>Verifies domain catalogs for categories, kinds, chocolate types, tempering curves, and allergens.</summary>
    [Fact]
    public void DomainCatalogs_ReturnExpectedValues()
    {
        Assert.True(GelatoRecipeCategories.IsValid(GelatoRecipeCategories.DairyCream));
        Assert.False(GelatoRecipeCategories.IsValid("INVALID"));
        Assert.Equal(6, GelatoRecipeCategories.All.Count);
        Assert.Equal(0.78m, GelatoRecipeCategories.TargetIceFraction(GelatoRecipeCategories.FruitSorbet));
        Assert.Equal(0.82m, GelatoRecipeCategories.TargetIceFraction(GelatoRecipeCategories.SemifreddoColdPastry));
        Assert.False(GelatoRecipeCategories.IsFrozen(GelatoRecipeCategories.GanacheChocolate));

        Assert.True(GelatoRecipeKinds.IsValid("flavor"));
        Assert.False(GelatoRecipeKinds.IsValid("unknown"));

        Assert.True(GelatoChocolateTypes.IsValid("dark"));
        Assert.False(GelatoChocolateTypes.IsValid("ruby"));

        Assert.Equal(3, GelatoTemperingCurveCatalog.Types.Count);
        Assert.Equal([45.0m, 50.0m], GelatoTemperingCurveCatalog.Curve("dark")["melt"]);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => GelatoTemperingCurveCatalog.Curve("unknown"));

        Assert.Equal(14, GelatoAllergenCatalog.Names("it").Count);
        Assert.Equal("Decongelato", GelatoAllergenCatalog.DefrostedNotice("it"));
        Assert.Equal("Defrosted", GelatoAllergenCatalog.DefrostedNotice("zz"));

        var scale = new ManualScaleAdapter();
        Assert.Equal("manual", scale.Source);
        Assert.Null(scale.Read("SCALE-1"));
    }

    /// <summary>Verifies <see cref="SaveGelatoRecipeCommandValidator"/> accepts valid payloads and rejects invalid ones.</summary>
    [Fact]
    public void SaveGelatoRecipeValidator_ValidatesCorrectly()
    {
        var validator = new SaveGelatoRecipeCommandValidator();
        var valid = new SaveGelatoRecipeCommand
        {
            Code = new Optional<string?>("REC-01"),
            Name = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["it"] = "Crema",
                ["de"] = "Creme",
                ["fr"] = "Crème",
                ["en"] = "Cream",
            }),
            Category = new Optional<string?>(GelatoRecipeCategories.DairyCream),
            Kind = new Optional<string?>("flavor"),
            Lines = new Optional<IReadOnlyList<GelatoRecipeLineInput>?>([new GelatoRecipeLineInput(Guid.NewGuid(), null, 500m)]),
        };

        Assert.True(validator.Validate(valid).IsValid);

        var invalidBothIds = valid with
        {
            Lines = new Optional<IReadOnlyList<GelatoRecipeLineInput>?>([new GelatoRecipeLineInput(Guid.NewGuid(), Guid.NewGuid(), 100m)]),
        };
        Assert.False(validator.Validate(invalidBothIds).IsValid);

        var invalidEmpty = new SaveGelatoRecipeCommand();
        Assert.False(validator.Validate(invalidEmpty).IsValid);
    }

    /// <summary>Verifies <see cref="BalanceGelatoRecipeCommandValidator"/>, <see cref="CloneGelatoRecipeCommandValidator"/>, and <see cref="ScaleGelatoRecipeCommandValidator"/>.</summary>
    [Fact]
    public void BalanceCloneScaleValidators_ValidateCorrectly()
    {
        var balanceValidator = new BalanceGelatoRecipeCommandValidator();
        var previewValid = new BalanceGelatoRecipeCommand
        {
            Category = new Optional<string?>(GelatoRecipeCategories.FruitSorbet),
            Lines = new Optional<IReadOnlyList<GelatoRecipeLineInput>?>([new GelatoRecipeLineInput(Guid.NewGuid(), null, 100m)]),
        };
        Assert.True(balanceValidator.Validate(previewValid).IsValid);

        var autoValid = new BalanceGelatoRecipeCommand
        {
            Category = new Optional<string?>(GelatoRecipeCategories.DairyCream),
            Targets = new Optional<GelatoAutoBalanceTargetsInput?>(new GelatoAutoBalanceTargetsInput(1000m, 180m, 260m, 8m, 9m, 39m)),
            Pool = new Optional<IReadOnlyList<GelatoAutoBalancePoolItemInput>?>([new GelatoAutoBalancePoolItemInput(Guid.NewGuid(), 0m, 500m)]),
        };
        Assert.True(balanceValidator.Validate(autoValid).IsValid);
        Assert.False(balanceValidator.Validate(new BalanceGelatoRecipeCommand()).IsValid);

        var cloneValidator = new CloneGelatoRecipeCommandValidator();
        Assert.True(cloneValidator.Validate(new CloneGelatoRecipeCommand { SourceRecipeId = Guid.NewGuid() }).IsValid);
        Assert.False(cloneValidator.Validate(new CloneGelatoRecipeCommand { Code = new Optional<string?>(new string('A', 49)) }).IsValid);

        var scaleValidator = new ScaleGelatoRecipeCommandValidator();
        Assert.True(scaleValidator.Validate(new ScaleGelatoRecipeCommand { BatchWeightGrams = new Optional<decimal?>(2000m) }).IsValid);
        Assert.False(scaleValidator.Validate(new ScaleGelatoRecipeCommand { BatchWeightGrams = new Optional<decimal?>(0m) }).IsValid);
    }

    /// <summary>Verifies <see cref="SaveGanacheSpecCommandValidator"/>, <see cref="RecordScaleReadingCommandValidator"/>, and <see cref="PublishGelatoShowcaseCommandValidator"/>.</summary>
    [Fact]
    public void GanacheScaleShowcaseValidators_ValidateCorrectly()
    {
        var ganacheValidator = new SaveGanacheSpecCommandValidator();
        Assert.True(ganacheValidator.Validate(new SaveGanacheSpecCommand
        {
            RecipeId = Guid.NewGuid(),
            ChocolateType = new Optional<string?>("dark"),
            Tempering = new Optional<GanacheTemperingInput?>(new GanacheTemperingInput(47m, 27.5m, 31.5m)),
        }).IsValid);
        Assert.False(ganacheValidator.Validate(new SaveGanacheSpecCommand
        {
            ChocolateType = new Optional<string?>("invalid"),
        }).IsValid);

        var scaleValidator = new RecordScaleReadingCommandValidator();
        Assert.True(scaleValidator.Validate(new RecordScaleReadingCommand { Grams = new Optional<decimal?>(250m) }).IsValid);
        Assert.False(scaleValidator.Validate(new RecordScaleReadingCommand { Grams = new Optional<decimal?>(-1m) }).IsValid);

        var showcaseValidator = new PublishGelatoShowcaseCommandValidator();
        Assert.True(showcaseValidator.Validate(new PublishGelatoShowcaseCommand
        {
            LocationKey = "main",
            Jurisdiction = new Optional<string?>("CH"),
            Slots = new Optional<IReadOnlyList<GelatoShowcaseSlotInput>?>([new GelatoShowcaseSlotInput(1, Guid.NewGuid())]),
        }).IsValid);
        Assert.False(showcaseValidator.Validate(new PublishGelatoShowcaseCommand
        {
            LocationKey = "main",
            Jurisdiction = new Optional<string?>("FR"),
            Slots = new Optional<IReadOnlyList<GelatoShowcaseSlotInput>?>([]),
        }).IsValid);
    }
}
