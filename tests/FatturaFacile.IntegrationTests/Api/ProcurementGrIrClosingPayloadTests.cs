// <copyright file="ProcurementGrIrClosingPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementGrIrClosingPayloadTests
{
    [Fact]
    public async Task Parse_ReadsThePeriod()
    {
        var command = await GrIrClosingPayload.Parse(Json(/*lang=json,strict*/ """{ "period": " 2026-11 " }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Equal("2026-11", command.Period);
    }

    [Fact]
    public async Task Parse_AnAbsentOrNonObjectBodyHasNoPeriod()
    {
        var absent = await GrIrClosingPayload.Parse(default).EnsureAsync(new PassThrough(), CancellationToken.None);
        var array = await GrIrClosingPayload.Parse(Json("[1]")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(absent.Period);
        Assert.Null(array.Period);
    }

    [Fact]
    public async Task Parse_ReportsATypeErrorOnThePeriod()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => GrIrClosingPayload.Parse(Json(/*lang=json,strict*/ """{ "period": 5 }""")).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(["period"], error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<RunGrIrClosingCommand>;
}
