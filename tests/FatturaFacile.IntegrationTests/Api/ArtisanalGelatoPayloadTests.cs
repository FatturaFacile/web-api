// <copyright file="ArtisanalGelatoPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.ArtisanalGelato;
using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Application.ArtisanalGelato.Orders;
using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Application.ArtisanalGelato.Showcase;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ArtisanalGelatoPayloadTests
{
    private const string NullLists = /*lang=json,strict*/ """{ "lines": null, "consumptions": null, "readings": null, "components": null, "slots": null, "pool": null, "targets": null, "tempering": null }""";

    private const string EmptyItems = /*lang=json,strict*/ """{ "lines": [ {} ], "consumptions": [ {} ], "readings": [ {} ], "components": [ {} ], "slots": [ {} ], "pool": [ {} ], "targets": {}, "tempering": {} }""";

    private static readonly Guid Id = Guid.Parse("11111111-2222-3333-4444-555555555555");

    [Fact]
    public async Task EveryList_IsAbsentWhenNotSent()
    {
        var body = Json("{}");

        Assert.False((await Ganache(body)).Lines.HasValue);
        Assert.False((await Ganache(body)).Tempering.HasValue);
        Assert.False((await StartLot(body)).Consumptions.HasValue);
        Assert.False((await Haccp(body)).Readings.HasValue);
        Assert.False((await Order(body)).Components.HasValue);
        Assert.False((await Recipe(body)).Lines.HasValue);
        Assert.False((await Balance(body)).Targets.HasValue);
        Assert.False((await Balance(body)).Pool.HasValue);
        Assert.False((await Showcase(body)).Slots.HasValue);
        Assert.False((await Spec(body)).Tempering.HasValue);
    }

    [Fact]
    public async Task EveryList_SentAsNullIsAPresentNull()
    {
        var body = Json(NullLists);

        var ganache = await Ganache(body);
        var balance = await Balance(body);
        var spec = await Spec(body);

        Assert.True(ganache.Lines.HasValue);
        Assert.Null(ganache.Lines.Value);
        Assert.True(ganache.Tempering.HasValue);
        Assert.Null(ganache.Tempering.Value);
        Assert.Null((await StartLot(body)).Consumptions.Value);
        Assert.Null((await Haccp(body)).Readings.Value);
        Assert.Null((await Order(body)).Components.Value);
        Assert.Null((await Recipe(body)).Lines.Value);
        Assert.True(balance.Targets.HasValue);
        Assert.Null(balance.Targets.Value);
        Assert.Null(balance.Pool.Value);
        Assert.Null((await Showcase(body)).Slots.Value);
        Assert.True(spec.Tempering.HasValue);
        Assert.Null(spec.Tempering.Value);
    }

    [Fact]
    public async Task Items_WithoutFieldsReadZeroesAndNulls()
    {
        var body = Json(EmptyItems);

        var ganache = await Ganache(body);
        var balance = await Balance(body);

        Assert.Equal(0m, Assert.Single(ganache.Lines.Value!).Grams);
        Assert.Null(ganache.Tempering.Value!.Melt);
        Assert.Equal(0m, Assert.Single((await StartLot(body)).Consumptions.Value!).Grams);
        Assert.Null(Assert.Single((await Haccp(body)).Readings.Value!).At);
        Assert.Null(Assert.Single((await Order(body)).Components.Value!).Label);
        Assert.Equal(0m, Assert.Single((await Recipe(body)).Lines.Value!).Grams);
        Assert.Null(balance.Targets.Value!.Weight);
        _ = Assert.Single(balance.Pool.Value!);
        _ = Assert.Single((await Showcase(body)).Slots.Value!);
        Assert.Null((await Spec(body)).Tempering.Value!.Cool);
    }

    [Fact]
    public async Task Items_ReadEveryField()
    {
        var id = Id.ToString("D");
        var body = Json($$"""
            {
              "lines": [ { "ingredient_id": "{{id}}", "grams": 12.5 } ],
              "consumptions": [ { "ingredient_id": "{{id}}", "raw_lot_code": "L1", "grams": "3" } ],
              "readings": [ { "at": "2031-03-04T10:00:00Z", "temperature_celsius": 85, "phase": "heat" }, { "at": "never" } ],
              "components": [ { "recipe_id": "{{id}}", "label": "Nut", "grams": 100, "quantity": 2, "unit_cost": 1.5 } ],
              "slots": [ { "slot_number": 3, "recipe_id": "{{id}}" } ],
              "pool": [ { "ingredient_id": "{{id}}", "min_grams": 1, "max_grams": 9 } ],
              "targets": { "weight": 1000, "pod": 18, "pac": 25, "total_fat": 8, "slng": 10, "total_solids": 38 },
              "tempering": { "melt": 45, "cool": 27, "work": 31 }
            }
            """);

        var ganache = await Ganache(body);
        var readings = (await Haccp(body)).Readings.Value!;
        var balance = await Balance(body);

        Assert.Equal((Id, 12.5m), (ganache.Lines.Value![0].IngredientId, ganache.Lines.Value[0].Grams));
        Assert.Equal((45m, 27m, 31m), (ganache.Tempering.Value!.Melt, ganache.Tempering.Value.Cool, ganache.Tempering.Value.Work));
        Assert.Equal("L1", Assert.Single((await StartLot(body)).Consumptions.Value!).RawLotCode);
        Assert.Equal(2, readings.Count);
        Assert.Equal(new DateTimeOffset(2031, 3, 4, 10, 0, 0, TimeSpan.Zero), readings[0].At);
        Assert.Null(readings[1].At);
        Assert.Equal("Nut", Assert.Single((await Order(body)).Components.Value!).Label);
        Assert.Equal(Id, Assert.Single((await Recipe(body)).Lines.Value!).IngredientId);
        Assert.Equal((1000m, 38m), (balance.Targets.Value!.Weight, balance.Targets.Value.TotalSolids));
        Assert.Equal(9m, Assert.Single(balance.Pool.Value!).MaxGrams);
        Assert.Equal(3, Assert.Single((await Showcase(body)).Slots.Value!).SlotNumber);
        Assert.Equal(31m, (await Spec(body)).Tempering.Value!.Work);
    }

    [Fact]
    public async Task Tempering_ThatIsNotAnObjectIsIgnored()
    {
        var body = Json(/*lang=json,strict*/ """{ "tempering": 5, "targets": 5 }""");

        Assert.False((await Ganache(body)).Tempering.HasValue);
        Assert.False((await Spec(body)).Tempering.HasValue);
        Assert.False((await Balance(body)).Targets.HasValue);
        Assert.False((await Ganache(Json("[]"))).Tempering.HasValue);
        Assert.False((await Spec(Json("[]"))).Tempering.HasValue);
        Assert.False((await Balance(Json("[]"))).Targets.HasValue);
    }

    [Fact]
    public async Task Items_ReportTheFieldsOfTheWrongType()
    {
        var body = Json(/*lang=json,strict*/ """{ "consumptions": [ { "grams": "many" } ] }""");

        Assert.Equal(["consumptions.0.grams"], await RefusedAsync(() => StartLot(body)));
    }

    private static Task<CalculateGanacheCommand> Ganache(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.GanacheAsync(body, new AcceptAllValidator<CalculateGanacheCommand>(), CancellationToken.None);

    private static Task<StartGelatoLotCommand> StartLot(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.StartLotAsync(body, new AcceptAllValidator<StartGelatoLotCommand>(), CancellationToken.None);

    private static Task<RecordGelatoHaccpReadingsCommand> Haccp(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.HaccpAsync(Id, body, new AcceptAllValidator<RecordGelatoHaccpReadingsCommand>(), CancellationToken.None);

    private static Task<CreateGelatoOrderCommand> Order(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.CreateOrderAsync(body, new AcceptAllValidator<CreateGelatoOrderCommand>(), CancellationToken.None);

    private static Task<SaveGelatoRecipeCommand> Recipe(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.SaveRecipeAsync(null, body, new AcceptAllValidator<SaveGelatoRecipeCommand>(), CancellationToken.None);

    private static Task<BalanceGelatoRecipeCommand> Balance(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.BalanceRecipeAsync(body, new AcceptAllValidator<BalanceGelatoRecipeCommand>(), CancellationToken.None);

    private static Task<PublishGelatoShowcaseCommand> Showcase(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.PublishShowcaseAsync("front", body, new AcceptAllValidator<PublishGelatoShowcaseCommand>(), CancellationToken.None);

    private static Task<SaveGanacheSpecCommand> Spec(System.Text.Json.JsonElement body) =>
        ArtisanalGelatoPayload.SaveGanacheSpecAsync(Id, body, new AcceptAllValidator<SaveGanacheSpecCommand>(), CancellationToken.None);
}
