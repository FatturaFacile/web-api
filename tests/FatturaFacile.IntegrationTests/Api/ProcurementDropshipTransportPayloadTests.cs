// <copyright file="ProcurementDropshipTransportPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementDropshipTransportPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var body = Json(/*lang=json,strict*/ """{ "carrier": " DHL ", "tracking_number": "T-1", "packages": "3", "gross_weight": 12.5, "transport_by": "supplier", "shipment_date": "2026-12-03" }""");

        var command = await DropshipTransportPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(Route, command.Id);
        var transport = command.Transport;
        Assert.Equal(("DHL", "T-1", 3, 12.5m, "supplier", new DateOnly(2026, 12, 3)), (transport.Carrier, transport.TrackingNumber, transport.Packages, transport.GrossWeight, transport.TransportBy, transport.ShipmentDate));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await DropshipTransportPayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(new DropshipTransportInput(), command.Transport);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAreNull()
    {
        var command = await DropshipTransportPayload.Parse(Json(/*lang=json,strict*/ """{ "carrier": null, "packages": "", "shipment_date": null }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(new DropshipTransportInput(), command.Transport);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "carrier": 1, "tracking_number": 2, "packages": "1.5", "gross_weight": "heavy", "transport_by": [], "shipment_date": "03/12/2026" }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => DropshipTransportPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["carrier", "gross_weight", "packages", "shipment_date", "tracking_number", "transport_by"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<IssueDropshipmentDdtCommand>;
}
