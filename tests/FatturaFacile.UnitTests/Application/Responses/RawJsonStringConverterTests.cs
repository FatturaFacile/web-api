// <copyright file="RawJsonStringConverterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Responses;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Responses;

public sealed class RawJsonStringConverterTests
{
    [Fact]
    public void Write_EmitsTheJsonTextAsRawJson()
    {
        var json = JsonSerializer.Serialize(new Holder(/*lang=json,strict*/ """[{"type":"RT01"}]"""));

        Assert.Equal(/*lang=json,strict*/ """{"Value":[{"type":"RT01"}]}""", json);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Write_EmitsNullForMissingOrBlankText(string? text) =>
        Assert.Equal(/*lang=json,strict*/ """{"Value":null}""", JsonSerializer.Serialize(new Holder(text)));

    [Fact]
    public void Write_NullWriter_Throws()
    {
        var converter = new RawJsonStringConverter();

        Assert.Throws<ArgumentNullException>(() => converter.Write(null!, "{}", JsonSerializerOptions.Default));
    }

    [Fact]
    public void Read_ReturnsTheRawTextOrNull()
    {
        var withValue = JsonSerializer.Deserialize<Holder>("""{"Value": {"a": 1}}""");
        var withNull = JsonSerializer.Deserialize<Holder>("""{"Value": null}""");

        Assert.Equal(/*lang=json,strict*/ """{"a": 1}""", withValue!.Value);
        Assert.Null(withNull!.Value);
    }

    [Fact]
    public void PassiveInvoiceDto_SerializesTheWithholdingsAsAJsonArray()
    {
        var harness = new PassiveInvoicesHarness();
        var invoice = harness.AddInvoice();
        invoice.SetWithholdings(/*lang=json,strict*/ """[{"type":"RT01","amount":"20.00"}]""");
        var dto = harness.Mapper.Map<PassiveInvoiceDto>(invoice);

        var json = JsonSerializer.Serialize(dto);

        Assert.Contains("\"Withholdings\":[{\"type\":\"RT01\",\"amount\":\"20.00\"}]", json, StringComparison.Ordinal);
    }

    private sealed record Holder([property: System.Text.Json.Serialization.JsonConverter(typeof(RawJsonStringConverter))] string? Value);
}
