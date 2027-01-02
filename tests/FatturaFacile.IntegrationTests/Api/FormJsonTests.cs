// <copyright file="FormJsonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.DocumentManagement;
using FatturaFacile.Api.ElectronicSignature;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class FormJsonTests
{
    [Fact]
    public void Signature_TypesTheNumbersAndTheFlagsAndKeepsTheOrderOfTheRows()
    {
        var json = SignatureFormJson.Build(Form(
            ("name", new StringValues("Contract")),
            ("amount", new StringValues("12.50")),
            ("expiration_days", new StringValues("soon")),
            ("send", new StringValues("yes")),
            ("is_active", new StringValues("0")),
            ("message", new StringValues(string.Empty)),
            ("subject", StringValues.Empty),
            ("signers[10][email]", new StringValues("c@example.test")),
            ("signers[2][email]", new StringValues(["a@example.test", "b@example.test"])),
            ("signers[2][signing_order]", new StringValues("1")),
            ("metadata[origin]", new StringValues("web")),
            ("metadata[2]", new StringValues("x"))));

        Assert.Equal("Contract", json.GetProperty("name").GetString());
        Assert.Equal(12.5m, json.GetProperty("amount").GetDecimal());
        Assert.Equal("soon", json.GetProperty("expiration_days").GetString());
        Assert.True(json.GetProperty("send").GetBoolean());
        Assert.False(json.GetProperty("is_active").GetBoolean());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, json.GetProperty("message").ValueKind);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, json.GetProperty("subject").ValueKind);
        Assert.Equal("b@example.test", json.GetProperty("signers")[0].GetProperty("email").GetString());
        Assert.Equal(1m, json.GetProperty("signers")[0].GetProperty("signing_order").GetDecimal());
        Assert.Equal("c@example.test", json.GetProperty("signers")[1].GetProperty("email").GetString());
        Assert.Equal("web", json.GetProperty("metadata").GetProperty("origin").GetString());
        Assert.Equal("x", json.GetProperty("metadata").GetProperty("2").GetString());
    }

    [Fact]
    public void Signature_AFieldRepeatedWithEmptyBracketsIsOneList()
    {
        var json = SignatureFormJson.Build(Form(("tags[]", new StringValues(["a", "b"]))));

        Assert.Equal(["a", "b"], json.GetProperty("tags").EnumerateArray().Select(x => x.GetString()));
    }

    [Fact]
    public void Dms_ReadsListsMapsAndFlags()
    {
        var json = DmsFormJson.ToJson(Form(
            ("tag_ids[]", new StringValues(["a", "b"])),
            ("capture[corners][10][x]", new StringValues("2")),
            ("capture[corners][9][x]", new StringValues("1")),
            ("is_confidential", new StringValues("true")),
            ("auto_enhance", new StringValues("maybe")),
            ("title", new StringValues(["a", "b"])),
            ("meta.kind", new StringValues("scan")),
            (string.Empty, new StringValues("ignored")),
            ("flat", new StringValues("1")),
            ("flat[deep]", new StringValues("2"))));

        Assert.Equal(["a", "b"], json.GetProperty("tag_ids").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("1", json.GetProperty("capture").GetProperty("corners")[0].GetProperty("x").GetString());
        Assert.True(json.GetProperty("is_confidential").GetBoolean());
        Assert.Equal("maybe", json.GetProperty("auto_enhance").GetString());
        Assert.Equal("a,b", json.GetProperty("title").GetString());
        Assert.Equal("scan", json.GetProperty("meta").GetProperty("kind").GetString());
        Assert.Equal("2", json.GetProperty("flat").GetProperty("deep").GetString());
    }

    private static FormCollection Form(params (string Key, StringValues Value)[] fields) =>
        new(fields.ToDictionary(f => f.Key, f => f.Value, StringComparer.Ordinal));
}
