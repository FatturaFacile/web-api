// <copyright file="ArubaPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ArubaPayloadTests
{
    [Fact]
    public async Task Upload_ReadsTheOptionsOfTheFormThenOfTheQueryString()
    {
        var form = new FormCollection(Values(("dry_run", "1"), ("sender_vat", " ")));
        var query = new QueryCollection(Values(("skip_extra_schema", "true"), ("sender_vat", " IT123 "), ("queue", "0")));

        var command = await ArubaPayload.UploadAsync("invoice", file: null, form, query, new AcceptAllValidator<UploadArubaInvoiceCommand>(), CancellationToken.None);
        var preflight = await ArubaPayload.PreflightAsync("invoice", file: null, form, query, new AcceptAllValidator<PreflightArubaUploadQuery>(), CancellationToken.None);
        var bare = await ArubaPayload.UploadAsync("invoice", file: null, new FormCollection(Values()), new QueryCollection(), new AcceptAllValidator<UploadArubaInvoiceCommand>(), CancellationToken.None);

        Assert.Equal((true, true, "IT123"), (command.DryRun, command.SkipExtraSchema, command.SenderVat));
        Assert.Equal((true, "IT123"), (preflight.SkipExtraSchema, preflight.SenderVat));
        Assert.Equal((false, false, null), (bare.DryRun, bare.SkipExtraSchema, bare.SenderVat));
    }

    [Fact]
    public async Task Upload_RefusesAnOptionThatIsNotABoolean()
    {
        var form = new FormCollection(Values(("dry_run", "perhaps")));

        Assert.Equal(
            ["dry_run"],
            await RefusedAsync(() => ArubaPayload.UploadAsync("invoice", file: null, form, new QueryCollection(), new AcceptAllValidator<UploadArubaInvoiceCommand>(), CancellationToken.None)));
    }

    [Fact]
    public void WebhookFields_ReadsEveryValueAsText()
    {
        var fields = ArubaPayload.WebhookFields(/*lang=json,strict*/ """{ "a": "x", "b": null, "c": 5 }""");

        Assert.Equal("x", fields["a"]);
        Assert.Null(fields["b"]);
        Assert.Equal("5", fields["c"]);
        _ = Assert.Throws<RequestValidationException>(() => ArubaPayload.WebhookFields("null"));
        _ = Assert.Throws<RequestValidationException>(() => ArubaPayload.WebhookFields("["));
    }

    private static Dictionary<string, StringValues> Values(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal);
}
