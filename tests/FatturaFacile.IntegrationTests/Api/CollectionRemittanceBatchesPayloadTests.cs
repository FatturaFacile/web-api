// <copyright file="CollectionRemittanceBatchesPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Api.CollectionRemittances;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CollectionRemittanceBatchesPayloadTests
{
    [Fact]
    public void Remittance_ReadsTheInstallmentsAndKeepsAnUnknownOneAsEmpty()
    {
        var id = Guid.NewGuid();

        var sent = CollectionRemittanceBatchesPayload.Remittance(Json($$"""{ "installment_ids": ["{{id}}", "x"], "grace_days": 2 }"""));
        var bare = CollectionRemittanceBatchesPayload.Remittance(Json("{}"));

        Assert.Equal([id, Guid.Empty], sent.InstallmentIds);
        Assert.Equal(2, sent.GraceDays);
        Assert.Empty(bare.InstallmentIds);
        _ = Assert.Throws<ValidationException>(() => CollectionRemittanceBatchesPayload.Remittance(Json(/*lang=json,strict*/ """{ "grace_days": "x" }""")));
        _ = Assert.Throws<ValidationException>(() => CollectionRemittanceBatchesPayload.Settlement(Json(/*lang=json,strict*/ """{ "as_of": "x" }""")));
    }

    [Fact]
    public async Task Unpaids_ReadsTheTypedEntries()
    {
        var command = await CollectionRemittanceBatchesPayload.UnpaidsAsync(
            Typed(/*lang=json,strict*/ """{ "preview": true, "default_bank_charges": 3, "default_penalty_rebill": "4", "entries": [ { "end_to_end_id": "E1" }, 5 ] }"""),
            CancellationToken.None);
        var bare = await CollectionRemittanceBatchesPayload.UnpaidsAsync(Typed("{}"), CancellationToken.None);

        Assert.True(command.Preview);
        Assert.Equal((3m, 4m), (command.DefaultBankCharges, command.DefaultPenaltyRebill));
        Assert.Equal(2, command.Entries.Count);
        Assert.False(bare.Preview);
        Assert.Equal((0m, 0m), (bare.DefaultBankCharges, bare.DefaultPenaltyRebill));
        _ = await Assert.ThrowsAsync<ValidationException>(() => CollectionRemittanceBatchesPayload.UnpaidsAsync(Typed("{"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ValidationException>(() => CollectionRemittanceBatchesPayload.UnpaidsAsync(Typed(/*lang=json,strict*/ """{ "entries": [ { "bank_charges": "x" } ] }"""), CancellationToken.None));
    }

    [Fact]
    public async Task Unpaids_ReadsTheReturnFile()
    {
        var command = await CollectionRemittanceBatchesPayload.UnpaidsAsync(
            Form("abc", ("preview", "1"), ("format", "cbi"), ("return_date", "2031-02-03"), ("default_bank_charges", "2.5"), ("default_penalty_rebill", "1")),
            CancellationToken.None);
        var bare = await CollectionRemittanceBatchesPayload.UnpaidsAsync(Form(content: null), CancellationToken.None);

        Assert.Equal((true, "cbi", "abc"), (command.Preview, command.Format, command.Content));
        Assert.Equal((new DateOnly(2031, 2, 3), 2.5m, 1m), (command.ReturnDate, command.DefaultBankCharges, command.DefaultPenaltyRebill));
        Assert.Null(bare.Content);
        Assert.Null(bare.ReturnDate);
        Assert.Equal(0m, bare.DefaultBankCharges);
    }

    [Theory]
    [InlineData("return_date", "3 February")]
    [InlineData("default_bank_charges", "much")]
    public async Task Unpaids_RefusesAFormValueOfTheWrongType(string field, string value) =>
        _ = await Assert.ThrowsAsync<ValidationException>(() => CollectionRemittanceBatchesPayload.UnpaidsAsync(Form(null, (field, value)), CancellationToken.None));

    private static HttpRequest Typed(string json)
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/json";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        return context.Request;
    }

    private static HttpRequest Form(string? content, params (string Key, string Value)[] fields)
    {
        var context = new DefaultHttpContext();
        var files = new FormFileCollection();
        if (content is not null)
        {
            var bytes = Encoding.UTF8.GetBytes(content);
            files.Add(new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", "returns.txt"));
        }

        context.Request.ContentType = "multipart/form-data; boundary=x";
        context.Request.Form = new FormCollection(fields.ToDictionary(f => f.Key, f => new StringValues(f.Value), StringComparer.Ordinal), files);
        return context.Request;
    }
}
