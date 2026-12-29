// <copyright file="FixedScaleDecimalJsonConverterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.UnitTests.Application.Responses;

public sealed class FixedScaleDecimalJsonConverterTests
{
    [Theory]
    [InlineData(2, 1.5, "\"1.50\"")]
    [InlineData(4, 12.0, "\"12.0000\"")]
    [InlineData(0, 3.4, "\"3\"")]
    public void Write_EmitsAFixedScaleString(int scale, double value, string expected)
    {
        var json = JsonSerializer.Serialize(Math.Round((decimal)value, 8, MidpointRounding.ToEven), new JsonSerializerOptions { Converters = { new FixedScaleDecimalJsonConverter(scale) } });

        Assert.Equal(expected, json);
    }

    [Fact]
    public void Write_NullWriter_Throws()
    {
        var converter = new FixedScaleDecimalJsonConverter(2);

        var exception = Assert.Throws<ArgumentNullException>(() => converter.Write(null!, 1m, new JsonSerializerOptions()));

        Assert.Equal("writer", exception.ParamName);
    }

    [Theory]
    [InlineData("\"1.50\"", 1.5)]
    [InlineData("\"1e1\"", 10.0)]
    [InlineData("2.25", 2.25)]
    [InlineData("7", 7.0)]
    public void Read_AcceptsStringsAndNumbers(string json, double expected)
    {
        var options = new JsonSerializerOptions { Converters = { new FixedScaleDecimalJsonConverter(2) } };

        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), JsonSerializer.Deserialize<decimal>(json, options));
    }

    [Fact]
    public void Read_ReadsFromTheReaderDirectly()
    {
        var converter = new FixedScaleDecimalJsonConverter(2);
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes("\"3.10\""));
        _ = reader.Read();

        Assert.Equal(3.10m, converter.Read(ref reader, typeof(decimal), new JsonSerializerOptions()));
    }
}
