// <copyright file="QueryStringReadersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Attendance;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.ShiftPlanning;
using FatturaFacile.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class QueryStringReadersTests
{
    [Fact]
    public void Attendance_ReadsAbsentAndTypedValues()
    {
        var id = Guid.NewGuid();
        var query = Query(("id", id.ToString("D")), ("day", "2031-02-03"), ("n", "-4"));
        var none = new QueryCollection();

        Assert.Equal((id, new DateOnly(2031, 2, 3), -4), (AttendanceQuery.Uuid(query, "id"), AttendanceQuery.Day(query, "day"), AttendanceQuery.Number(query, "n")));
        Assert.Equal((null, null, null), (AttendanceQuery.Uuid(none, "id"), AttendanceQuery.Day(none, "day"), AttendanceQuery.Number(none, "n")));
        _ = Assert.Throws<RequestValidationException>(() => AttendanceQuery.Uuid(Query(("id", "x")), "id"));
        _ = Assert.Throws<RequestValidationException>(() => AttendanceQuery.Day(Query(("day", "x")), "day"));
        _ = Assert.Throws<RequestValidationException>(() => AttendanceQuery.Number(Query(("n", "x")), "n"));
    }

    [Fact]
    public void QueryReader_ReadsAbsentAndTypedValues()
    {
        var reader = new QueryReader(Query(("id", "x"), ("n", "3"), ("m", "2.5"), ("day", "2031-02-03"), ("text", " a ")));
        var none = new QueryReader(new QueryCollection());

        Assert.Equal((3, 2.5m, new DateOnly(2031, 2, 3), "a"), (reader.ReadInt("n"), reader.ReadDecimal("m"), reader.ReadDate("day"), reader.ReadText("text")));
        Assert.Equal((null, null, null, null, null), (none.ReadGuid("id"), none.ReadInt("n"), none.ReadDecimal("m"), none.ReadDate("day"), none.ReadText("text")));
        _ = Assert.Throws<RequestValidationException>(() => reader.ReadGuid("id"));
        _ = Assert.Throws<RequestValidationException>(() => reader.ReadInt("m"));
    }

    [Fact]
    public void ShiftPlanning_ReadsTheRangeAndRefusesWhatIsWrong()
    {
        var read = ShiftPlanningQuery.Read(Query(("from", "2031-01-01"), ("to", "2031-01-31"), ("group_by", "role")));
        var open = ShiftPlanningQuery.Read(Query(("to", "2031-01-31")));

        Assert.Equal((new DateOnly(2031, 1, 1), new DateOnly(2031, 1, 31), "role", null), (read.From, read.To, read.GroupBy, read.Status));
        Assert.Null(open.From);
        var error = Assert.Throws<RequestValidationException>(() => ShiftPlanningQuery.Read(Query(("from", "2031-02-01"), ("to", "2031-01-01"), ("period_type", "x"), ("status", "x"), ("group_by", "x"))));
        Assert.Equal(["group_by", "period_type", "status", "to"], error.Errors.Keys.Order(StringComparer.Ordinal));
        _ = Assert.Throws<RequestValidationException>(() => ShiftPlanningQuery.Read(Query(("from", "x"))));
    }

    [Fact]
    public void Rfq_ReadsTheSuppliersTheWeightsAndTheLines()
    {
        var reader = new JsonFieldReader();
        var id = Guid.NewGuid();
        var body = Json($$"""{ "ids": ["{{id}}", "x"], "evaluation_weights": { "price_weight": 60, "payment_terms_weight": 5 }, "lines": [ { "required_by_date": "2031-02-03", "uom": "kg" }, { "requested_delivery_date": "2031-03-04", "unit_of_measure": "pc" } ] }""");
        var empty = Json("{}");

        Assert.Equal([id, Guid.Empty], RfqPayloadReader.Guids(reader, body, "ids"));
        Assert.Equal(5, RfqPayloadReader.Weights(reader, body, withPayment: true)!.PaymentTermsWeight);
        Assert.Null(RfqPayloadReader.Weights(reader, body, withPayment: false)!.PaymentTermsWeight);
        var lines = RfqPayloadReader.Lines(reader, body, withRequiredBy: true)!;
        Assert.Equal((new DateOnly(2031, 2, 3), "kg"), (lines[0].RequestedDeliveryDate, lines[0].Uom));
        Assert.Equal((new DateOnly(2031, 3, 4), "pc"), (lines[1].RequestedDeliveryDate, lines[1].Uom));
        Assert.Null(RfqPayloadReader.Lines(reader, body, withRequiredBy: false)![0].RequestedDeliveryDate);
        Assert.Null(RfqPayloadReader.Guids(reader, empty, "ids"));
        Assert.Null(RfqPayloadReader.Weights(reader, empty, withPayment: true));
        Assert.Null(RfqPayloadReader.Lines(reader, empty, withRequiredBy: true));
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}
