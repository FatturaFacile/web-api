// <copyright file="ProcurementDropshipVatSchemePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementDropshipVatSchemePayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsTheSchemeAndTheReason()
    {
        var command = await DropshipVatSchemePayload.Parse(Json(/*lang=json,strict*/ """{ "vat_scheme": " export ", "reason": " Agreed " }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal((Route, "export", "Agreed"), (command.Id, command.VatScheme, command.Reason));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await DropshipVatSchemePayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.VatScheme);
        Assert.Null(command.Reason);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => DropshipVatSchemePayload.Parse(Json(/*lang=json,strict*/ """{ "vat_scheme": 1, "reason": [] }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["reason", "vat_scheme"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ReadList_ReadsTheFiltersAndTheGrid()
    {
        var salesOrder = Guid.NewGuid().ToString();
        var query = new QueryCollection(new Dictionary<string, StringValues> { ["status"] = "pending", ["sales_order_id"] = salesOrder, ["page"] = "2", ["per_page"] = "5" });

        var read = DropshipmentHttp.ReadList(query);

        Assert.Equal(("pending", salesOrder, 2, 5), (read.Status, read.SalesOrderId, read.Grid.Page, read.Grid.PerPage));
    }

    [Fact]
    public void ReadList_BlankFiltersAreNull()
    {
        var read = DropshipmentHttp.ReadList(new QueryCollection(new Dictionary<string, StringValues> { ["status"] = " " }));

        Assert.Null(read.Status);
        Assert.Null(read.SalesOrderId);
    }

    [Fact]
    public void ReadList_RefusesAMissingQuery() =>
        Assert.Throws<ArgumentNullException>(() => DropshipmentHttp.ReadList(null!));

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<OverrideDropshipmentVatSchemeCommand>;
}
