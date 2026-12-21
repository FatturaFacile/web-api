// <copyright file="GelatoDomainAndValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Ingredients;
using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Application.ArtisanalGelato.Orders;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.UnitTests.ArtisanalGelato;

/// <summary>
/// Unit tests for artisanal gelato domain helpers and FluentValidation validators.
/// </summary>
public sealed class GelatoDomainAndValidatorsTests
{
    /// <summary>Verifies GelatoMath rounding and overrun calculation.</summary>
    [Fact]
    public void GelatoMath_OverrunAndRounding_WorkAsExpected()
    {
        Assert.Equal(2.35m, GelatoMath.Round(2.345m, 2));
        Assert.Equal(40.00m, GelatoMath.OverrunPercent(7.0m, 5.0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => GelatoMath.OverrunPercent(5.0m, 0m));
    }

    /// <summary>Verifies order status transitions.</summary>
    /// <param name="current">The current status.</param>
    /// <param name="next">The next status.</param>
    /// <param name="expected">Whether the transition is allowed.</param>
    [Theory]
    [InlineData(GelatoOrderStatuses.PreOrder, GelatoOrderStatuses.Confirmed, true)]
    [InlineData(GelatoOrderStatuses.PreOrder, GelatoOrderStatuses.Cancelled, true)]
    [InlineData(GelatoOrderStatuses.PreOrder, GelatoOrderStatuses.Collected, false)]
    [InlineData(GelatoOrderStatuses.Confirmed, GelatoOrderStatuses.Ready, true)]
    [InlineData(GelatoOrderStatuses.Ready, GelatoOrderStatuses.Collected, true)]
    [InlineData(GelatoOrderStatuses.Collected, GelatoOrderStatuses.Cancelled, false)]
    [InlineData(GelatoOrderStatuses.Cancelled, GelatoOrderStatuses.Confirmed, false)]
    public void OrderStatuses_TransitionMatrix(string current, string next, bool expected) =>
        Assert.Equal(expected, GelatoOrderStatuses.CanTransition(current, next));

    /// <summary>Verifies domain catalog validators.</summary>
    [Fact]
    public void DomainCatalogs_ValidateKnownCodes()
    {
        Assert.True(GelatoAllergenCatalog.IsValid("milk"));
        Assert.False(GelatoAllergenCatalog.IsValid("unknown"));
        Assert.True(GelatoSoluteClasses.IsValid("sucrose"));
        Assert.False(GelatoSoluteClasses.IsValid("fructose"));
        Assert.True(GelatoLotKinds.IsValid("base"));
        Assert.False(GelatoLotKinds.IsValid("other"));
        Assert.True(GelatoLotMethods.IsValid("two_stage"));
        Assert.False(GelatoLotMethods.IsValid("three_stage"));
        Assert.True(GelatoHaccpPhases.IsValid("harden"));
        Assert.False(GelatoHaccpPhases.IsValid("boil"));
        Assert.True(GelatoOrderKinds.IsValid("gelato_cake"));
        Assert.False(GelatoOrderKinds.IsValid("cone"));
    }

    /// <summary>Verifies ingredient validator catches missing required fields and invalid enums.</summary>
    [Fact]
    public void SaveIngredientValidator_RejectsInvalidPayload()
    {
        var validator = new SaveGelatoIngredientCommandValidator();
        var invalid = new SaveGelatoIngredientCommand
        {
            Code = new Optional<string?>(string.Empty),
            Name = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "Latte" }),
            Category = new Optional<string?>(string.Empty),
            SoluteClass = new Optional<string?>("invalid"),
            Allergens = new Optional<IReadOnlyList<string>?>(["not_an_allergen"]),
        };

        var result = validator.Validate(invalid);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "Code.Value", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "name.de", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "SoluteClass.Value", StringComparison.Ordinal));
    }

    /// <summary>Verifies lot, ganache, and order validators reject invalid payloads.</summary>
    [Fact]
    public void OtherValidators_RejectInvalidPayloads()
    {
        var ganacheResult = new CalculateGanacheCommandValidator().Validate(new CalculateGanacheCommand
        {
            ChocolateType = new Optional<string?>("ruby"),
            Tempering = new Optional<GanacheTemperingInput?>(new GanacheTemperingInput(90m, null, 30m)),
        });
        Assert.False(ganacheResult.IsValid);

        var lotResult = new StartGelatoLotCommandValidator().Validate(new StartGelatoLotCommand
        {
            Kind = new Optional<string?>("invalid"),
            Consumptions = new Optional<IReadOnlyList<GelatoLotConsumptionInput>?>([new(null, null, null, 0m)]),
        });
        Assert.False(lotResult.IsValid);

        var haccpResult = new RecordGelatoHaccpReadingsCommandValidator().Validate(new RecordGelatoHaccpReadingsCommand
        {
            Readings = new Optional<IReadOnlyList<GelatoHaccpReadingInput>?>([new(null, 200m, "bad")]),
        });
        Assert.False(haccpResult.IsValid);

        var completeResult = new CompleteGelatoLotCommandValidator().Validate(new CompleteGelatoLotCommand
        {
            YieldGrams = new Optional<decimal?>(-5m),
        });
        Assert.False(completeResult.IsValid);

        var orderResult = new CreateGelatoOrderCommandValidator().Validate(new CreateGelatoOrderCommand
        {
            Kind = new Optional<string?>("invalid"),
            CustomerName = new Optional<string?>(string.Empty),
            Components = new Optional<IReadOnlyList<GelatoOrderComponentDto>?>([]),
            TotalPrice = new Optional<decimal?>(-1m),
        });
        Assert.False(orderResult.IsValid);

        var statusResult = new UpdateGelatoOrderStatusCommandValidator().Validate(new UpdateGelatoOrderStatusCommand
        {
            Status = new Optional<string?>("pre_order"),
        });
        Assert.False(statusResult.IsValid);
    }
}
