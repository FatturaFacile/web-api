// <copyright file="FixedScaleDecimalAttributeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.UnitTests.Application.Responses;

public sealed class FixedScaleDecimalAttributeTests
{
    [Fact]
    public void Constructor_ExposesTheScale() =>
        Assert.Equal(3, new FixedScaleDecimalAttribute(3).Scale);

    [Fact]
    public void CreateConverter_BuildsAFixedScaleConverter()
    {
        var converter = new FixedScaleDecimalAttribute(2).CreateConverter(typeof(decimal));

        Assert.IsType<FixedScaleDecimalJsonConverter>(converter);
    }

    [Fact]
    public void Serialize_AppliesTheScaleToAnnotatedProperties()
    {
        var json = JsonSerializer.Serialize(new Sample(1.5m, null, 2m));

        Assert.Equal(/*lang=json,strict*/ "{\"Rate\":\"1.5000\",\"Optional\":null,\"Plain\":2}", json);
    }

    [Fact]
    public void Serialize_AppliesTheScaleToANullableValue()
    {
        var json = JsonSerializer.Serialize(new Sample(1m, 0.5m, 2m));

        Assert.Contains("\"Optional\":\"0.5000\"", json, StringComparison.Ordinal);
    }

    private sealed record Sample(
        [property: FixedScaleDecimal(4)] decimal Rate,
        [property: FixedScaleDecimal(4)] decimal? Optional,
        decimal Plain);
}
