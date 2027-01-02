// <copyright file="PlanningRequestReadersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Controlling;
using FatturaFacile.Api.Esterometro;
using FatturaFacile.Api.MultiBranch;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class PlanningRequestReadersTests
{
    private static readonly Guid Id = Guid.Parse("11111111-2222-3333-4444-555555555555");

    [Theory]
    [InlineData("Planning", "planned")]
    [InlineData("planned", "planned")]
    [InlineData("Active", "active")]
    [InlineData("On Hold", "on_hold")]
    [InlineData("completed", "completed")]
    [InlineData("canceled", "cancelled")]
    [InlineData("Cancelled", "cancelled")]
    [InlineData("other", "other")]
    public void ProjectStatus_AcceptsTheContractNames(string sent, string expected) =>
        Assert.Equal(expected, ProjectPayload.StatusChange(Id, Json($$"""{ "status": "{{sent}}" }""")).Status);

    [Fact]
    public void ProjectStatus_WithoutFieldsHasNoStatusAndNoReason()
    {
        Assert.Null(ProjectPayload.StatusChange(Id, Json("{}")).Status);
        Assert.Null(ProjectPayload.Reason(body: null));
        Assert.Equal("late", ProjectPayload.Reason(Json(/*lang=json,strict*/ """{ "reason": "late" }""")));
    }

    [Fact]
    public async Task BudgetLines_ReadTheMonthsThatWereSent()
    {
        var validator = new AcceptAllValidator<BulkBudgetLinesCommand>();

        var sent = await ControllingBudgetPayload.LinesAsync(Id, Json(/*lang=json,strict*/ """{ "lines": [ { "month_01": 5, "month_12": null } ] }"""), validator, CancellationToken.None);
        var none = await ControllingBudgetPayload.LinesAsync(Id, Json(/*lang=json,strict*/ """{ "lines": null }"""), validator, CancellationToken.None);
        var absent = await ControllingBudgetPayload.LinesAsync(Id, Json("{}"), validator, CancellationToken.None);

        var months = Assert.Single(sent.Lines).Months;
        Assert.Equal((5m, 0m, 2), (months[1], months[12], months.Count));
        Assert.Empty(none.Lines);
        Assert.Empty(absent.Lines);
    }

    [Fact]
    public async Task Forecast_IgnoresOverridesThatCanMatchNoLine()
    {
        var validator = new AcceptAllValidator<GenerateRollingForecastCommand>();
        var body = Json($$"""{ "overrides": { "{{Id}}": { "1": 10, "x": 3, "2": null }, "nope": { "1": 1 }, "{{Guid.NewGuid()}}": 5 } }""");

        var sent = await ControllingBudgetPayload.ForecastAsync(Id, body, validator, CancellationToken.None);
        var none = await ControllingBudgetPayload.ForecastAsync(Id, Json(/*lang=json,strict*/ """{ "overrides": null }"""), validator, CancellationToken.None);

        var line = Assert.Single(sent.Overrides);
        Assert.Equal(Id, line.Key);
        Assert.Equal(10m, Assert.Single(line.Value).Value);
        Assert.Empty(none.Overrides);
    }

    [Fact]
    public async Task GeoPriceList_ReadsTheZonesTheTiersAndTheOverrides()
    {
        var body = Json($$"""
            {
              "region_canton_or_branch_list": { "countries": [" CH ", 5], "cantons": null },
              "transport_zone_weight_tiers": [ { "up_to_kg": 10, "amount": 5 } ],
              "overrides": [ { "product_id": "{{Id}}", "override_unit_price": 2 } ]
            }
            """);

        var list = await MultiBranchPayload.GeoPriceListAsync(id: null, body, new AcceptAllValidator<SaveGeoPriceListCommand>(), CancellationToken.None);
        var synced = await MultiBranchPayload.GeoOverridesAsync(Id, body, new AcceptAllValidator<SyncGeoPriceOverridesCommand>(), CancellationToken.None);
        var nothing = await MultiBranchPayload.GeoOverridesAsync(Id, Json("{}"), new AcceptAllValidator<SyncGeoPriceOverridesCommand>(), CancellationToken.None);

        Assert.Equal(["CH", "5"], list.Zones.Value!.Countries);
        Assert.Empty(list.Zones.Value.Cantons);
        Assert.Equal(10m, Assert.Single(list.TransportZoneWeightTiers.Value!).UpToKg);
        Assert.Equal(Id, Assert.Single(synced.Overrides!).ProductId);
        Assert.Null(nothing.Overrides);
    }

    [Theory]
    [InlineData("""{}""", false)]
    [InlineData("""{ "region_canton_or_branch_list": null, "transport_zone_weight_tiers": null, "overrides": null }""", true)]
    [InlineData("""{ "region_canton_or_branch_list": [] }""", true)]
    public async Task GeoPriceList_WithoutZonesReadsNone(string body, bool sent)
    {
        var list = await MultiBranchPayload.GeoPriceListAsync(id: null, Json(body), new AcceptAllValidator<SaveGeoPriceListCommand>(), CancellationToken.None);

        Assert.Equal(sent, list.Zones.HasValue);
        Assert.Null(list.Zones.Value);
        Assert.Null(list.TransportZoneWeightTiers.Value);
    }

    [Fact]
    public async Task BranchAssignments_DefaultTheFlags()
    {
        var validator = new AcceptAllValidator<SaveBranchAssignmentsCommand>();

        var sent = await MultiBranchPayload.AssignmentsAsync(Id, Json(/*lang=json,strict*/ """{ "assignments": [ {}, { "is_default_branch": true, "can_view_all_branches": true } ] }"""), validator, CancellationToken.None);
        var none = await MultiBranchPayload.AssignmentsAsync(Id, Json("{}"), validator, CancellationToken.None);

        Assert.False(sent.Assignments![0].IsDefaultBranch);
        Assert.True(sent.Assignments[1].CanViewAllBranches);
        Assert.Null(none.Assignments);
    }

    [Fact]
    public async Task SelfInvoiceChange_ReadsTheSupplierAddressOnlyWhenItIsAnObject()
    {
        var validator = new AcceptAllValidator<UpdateSelfInvoiceCommand>();

        var sent = await EsterometroPayload.UpdateAsync(Id, includeXml: false, Json(/*lang=json,strict*/ """{ "supplier_address": { "city": "Como" } }"""), validator, CancellationToken.None);
        var cleared = await EsterometroPayload.UpdateAsync(Id, includeXml: false, Json(/*lang=json,strict*/ """{ "supplier_address": null }"""), validator, CancellationToken.None);
        var absent = await EsterometroPayload.UpdateAsync(Id, includeXml: false, Json("{}"), validator, CancellationToken.None);

        Assert.Equal("Como", sent.SupplierAddress.Value!.City);
        Assert.True(cleared.SupplierAddress.HasValue);
        Assert.Null(cleared.SupplierAddress.Value);
        Assert.False(absent.SupplierAddress.HasValue);
    }
}
