// <copyright file="ProcurementSupplierInvoiceApprovalPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementSupplierInvoiceApprovalPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsTheCostCenter()
    {
        var costCenter = Guid.NewGuid();

        var command = await SupplierInvoiceApprovalPayload.Parse(Json($$"""{ "cost_center_id": "{{costCenter}}" }""")).EnsureAsync(Route, CancellationToken.None);

        Assert.Equal((Route, costCenter), (command.Id, command.CostCenterId));
    }

    [Fact]
    public async Task Parse_ARequestWithoutABodyHasNoCostCenter()
    {
        var command = await SupplierInvoiceApprovalPayload.Parse(null).EnsureAsync(Route, CancellationToken.None);

        Assert.Null(command.CostCenterId);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrors()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => SupplierInvoiceApprovalPayload.Parse(Json(/*lang=json,strict*/ """{ "cost_center_id": "x" }""")).EnsureAsync(Route, CancellationToken.None));

        Assert.Equal(["cost_center_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task EnsureAsync_HonoursACancelledToken()
    {
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        _ = await Assert.ThrowsAsync<OperationCanceledException>(() => SupplierInvoiceApprovalPayload.Parse(null).EnsureAsync(Route, source.Token));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
