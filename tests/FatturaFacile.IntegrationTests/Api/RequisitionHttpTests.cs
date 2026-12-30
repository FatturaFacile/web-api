// <copyright file="RequisitionHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.Buying;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RequisitionHttpTests
{
    [Fact]
    public void ReadList_ParsesEveryFilter()
    {
        var (costCenter, project, requester) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        (string, string)[] pairs =
        [
            ("status", "approved"),
            ("urgency", "high"),
            ("cost_center_id", costCenter.ToString()),
            ("project_id", project.ToString()),
            ("requester_id", requester.ToString()),
            ("date_from", "2030-01-01"),
            ("date_to", "2030-01-31"),
            ("search", "chairs"),
            ("page", "2"),
            ("per_page", "5"),
        ];
        var query = Query(pairs);

        var result = RequisitionHttp.ReadList(query, pendingForCaller: true);

        Assert.Equal(("approved", "high", costCenter, project, requester), (result.Status, result.Urgency, result.CostCenterId, result.ProjectId, result.RequesterId));
        Assert.Equal((new DateOnly(2030, 1, 1), new DateOnly(2030, 1, 31), "chairs", true), (result.DateFrom, result.DateTo, result.Search, result.PendingForCaller));
        Assert.Equal((2, 5), (result.Grid.Page, result.Grid.PerPage));
    }

    [Fact]
    public void ReadList_FallsBackToRequestedByAndIgnoresBlankOrInvalidValues()
    {
        var requester = Guid.NewGuid();

        var fallback = RequisitionHttp.ReadList(Query(("requested_by", requester.ToString())), pendingForCaller: false);
        var blank = RequisitionHttp.ReadList(Query(("status", "  "), ("cost_center_id", "nope"), ("date_from", "01/01/2030"), ("date_to", string.Empty)), pendingForCaller: false);

        Assert.Equal(requester, fallback.RequesterId);
        Assert.False(fallback.PendingForCaller);
        Assert.Equal((null, null, null), (blank.Status, blank.DateFrom, blank.DateTo));

        // A malformed identifier matches no row instead of dropping the filter
        Assert.Equal(Guid.Empty, blank.CostCenterId);
    }

    [Fact]
    public void ReadList_RejectsANullQuery() =>
        Assert.Throws<ArgumentNullException>(() => RequisitionHttp.ReadList(null!, pendingForCaller: false));

    [Fact]
    public void ReadString_ReadsStringFieldsOfAnObjectBodyOnly()
    {
        Assert.Equal("web", RequisitionHttp.ReadString(Json(/*lang=json,strict*/ """{ "channel": "web" }"""), "channel"));
        Assert.Null(RequisitionHttp.ReadString(Json(/*lang=json,strict*/ """{ "channel": 5 }"""), "channel"));
        Assert.Null(RequisitionHttp.ReadString(Json(/*lang=json,strict*/ """{ "other": "x" }"""), "channel"));
        Assert.Null(RequisitionHttp.ReadString(Json("""["channel"]"""), "channel"));
        Assert.Null(RequisitionHttp.ReadString(null, "channel"));
    }

    [Fact]
    public void Flag_IsTrueOnlyForABooleanTrueInAnObjectBody()
    {
        Assert.True(RequisitionHttp.Flag(Json(/*lang=json,strict*/ """{ "ack": true }"""), "ack"));
        Assert.False(RequisitionHttp.Flag(Json(/*lang=json,strict*/ """{ "ack": false }"""), "ack"));
        Assert.False(RequisitionHttp.Flag(Json(/*lang=json,strict*/ """{ "ack": "true" }"""), "ack"));
        Assert.False(RequisitionHttp.Flag(Json("{}"), "ack"));
        Assert.False(RequisitionHttp.Flag(Json("[true]"), "ack"));
        Assert.False(RequisitionHttp.Flag(null, "ack"));
    }

    [Fact]
    public void Address_AndAgent_ReadTheCallerOrNull()
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.9");
        context.Request.Headers.UserAgent = "UnitTest/1.0";
        var bare = new DefaultHttpContext();

        Assert.Equal(("203.0.113.9", "UnitTest/1.0"), (RequisitionHttp.Address(context), RequisitionHttp.Agent(context)));
        Assert.Equal((null, null), (RequisitionHttp.Address(bare), RequisitionHttp.Agent(bare)));
    }

    [Fact]
    public void Address_AndAgent_RejectANullContext()
    {
        Assert.Throws<ArgumentNullException>(() => RequisitionHttp.Address(null!));
        Assert.Throws<ArgumentNullException>(() => RequisitionHttp.Agent(null!));
    }

    [Fact]
    public void Envelope_WrapsAPageOrTheColumnValues()
    {
        var page = GridResult.FromPage(new GridPagedResult<string>(["a", "b"], total: 5, currentPage: 1, perPage: 2));
        var values = GridResult.FromValues<string>(new GridValuesResult("status", [new GridValue("draft", 2)], Truncated: false));

        var paged = Assert.IsType<ApiResponse<IReadOnlyList<string>>>(RequisitionHttp.Envelope(page, "Listed"));
        var distinct = Assert.IsType<ApiResponse<IReadOnlyList<GridValue>>>(RequisitionHttp.Envelope(values, "Listed"));

        Assert.Equal(("Listed", 2, 5), (paged.Message, paged.Data!.Count, paged.Meta!["total"]));
        Assert.Equal(("status", 1), (distinct.Meta!["column"], distinct.Data!.Count));
    }

    [Fact]
    public void Envelope_RejectsANullResult() =>
        Assert.Throws<ArgumentNullException>(() => RequisitionHttp.Envelope<string>(null!, "x"));

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(pair => pair.Key, pair => new StringValues(pair.Value), StringComparer.Ordinal));
}
