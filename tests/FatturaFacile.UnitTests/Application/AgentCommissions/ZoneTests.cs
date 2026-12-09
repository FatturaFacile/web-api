// <copyright file="ZoneTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Zones;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class ZoneTests
{
    [Fact]
    public async Task Create_StoresTheZone()
    {
        var h = new AgentCommissionsHarness();
        var command = new CreateZoneCommand { Code = Opt.S("CH-TI"), Name = Opt.S("Ticino"), Country = Opt.S("CH"), Regions = Opt.L("TI", "GR") };

        var zone = await Creator(h).Handle(command, default);
        var bare = await Creator(h).Handle(new CreateZoneCommand { Code = Opt.S("ALL"), Name = Opt.S("Everywhere") }, default);

        Assert.Equal(2, h.Zones.Added.Count);
        Assert.Equal("CH-TI", zone.Code);
        Assert.Equal("CH", zone.Country);
        Assert.Equal(["TI", "GR"], zone.Regions);
        Assert.True(zone.IsActive);
        Assert.Empty(bare.Regions);
        Assert.Null(bare.Country);
        Assert.Equal(2, h.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Creator(h).Handle(null!, default));
    }

    [Fact]
    public async Task Create_RefusesACodeAlreadyInUse()
    {
        var h = new AgentCommissionsHarness();
        _ = h.AddZone("CH-TI");

        var refused = await Assert.ThrowsAsync<FieldRuleViolationException>(() =>
            Creator(h).Handle(new CreateZoneCommand { Code = Opt.S("CH-TI"), Name = Opt.S("Again") }, default));

        Assert.Equal(AgentCommissionsErrors.ZoneCodeTaken, refused.Code);
        Assert.Equal("code", refused.Field);
        Assert.Empty(h.Zones.Added);
    }

    [Fact]
    public async Task Update_ChangesTheFieldsSent_AndMayKeepItsOwnCode()
    {
        var h = new AgentCommissionsHarness();
        var zone = h.AddZone("CH-TI", "CH", ["TI"]);

        var renamed = await Updater(h).Handle(new UpdateZoneCommand { Id = zone.Id, Code = Opt.S("CH-TI"), Name = Opt.S("Ticino 2"), IsActive = Opt.B(false) }, default);
        var moved = await Updater(h).Handle(new UpdateZoneCommand { Id = zone.Id, Code = Opt.S("CH-GR"), Country = Opt.S("IT"), Regions = Opt.L("MI") }, default);
        var cleared = await Updater(h).Handle(new UpdateZoneCommand { Id = zone.Id, Country = Opt.S(null), Regions = Opt.L(null) }, default);

        Assert.Equal("Ticino 2", renamed.Name);
        Assert.False(renamed.IsActive);
        Assert.Equal(["TI"], renamed.Regions);
        Assert.Equal("CH-GR", moved.Code);
        Assert.Equal("IT", moved.Country);
        Assert.Equal(["MI"], moved.Regions);
        Assert.Null(cleared.Country);
        Assert.Empty(cleared.Regions);
        Assert.Equal("Ticino 2", cleared.Name);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Updater(h).Handle(null!, default));
    }

    [Fact]
    public async Task Update_RefusesTheCodeOfAnotherZone_AndUnknownZones()
    {
        var h = new AgentCommissionsHarness();
        _ = h.AddZone("A");
        var other = h.AddZone("B");

        var taken = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Updater(h).Handle(new UpdateZoneCommand { Id = other.Id, Code = Opt.S("A") }, default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Updater(h).Handle(new UpdateZoneCommand { Id = Guid.CreateVersion7() }, default));

        Assert.Equal(AgentCommissionsErrors.ZoneCodeTaken, taken.Code);
        Assert.Equal(AgentCommissionsErrors.ZoneNotFound, missing.Code);
        Assert.Equal(0, h.Saves);
    }

    [Fact]
    public async Task Delete_DetachesAndDeactivatesTheRulesOfTheZone()
    {
        var h = new AgentCommissionsHarness();
        var zone = h.AddZone("CH-TI");
        var linked = h.AddRule("Linked", r => r.ZoneId = zone.Id);
        var free = h.AddRule("Free");
        var handler = new DeleteZoneCommandHandler(h.Catalogue, h.Zones, h.Rules, h.UnitOfWork.Object);

        Assert.True(await handler.Handle(new DeleteZoneCommand(zone.Id), default));

        Assert.Empty(h.Zones.Items);
        Assert.Null(linked.ZoneId);
        Assert.False(linked.IsActive);
        Assert.Same(linked, Assert.Single(h.Rules.Updated));
        Assert.True(free.IsActive);
        Assert.Equal(1, h.Saves);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteZoneCommand(zone.Id), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task List_ReturnsTheZonesByCode()
    {
        var h = new AgentCommissionsHarness();
        _ = h.AddZone("b");
        _ = h.AddZone("A");
        _ = h.AddZone("a");
        var handler = new ListZonesQueryHandler(h.Catalogue);

        var zones = await handler.Handle(new ListZonesQuery(), default);

        Assert.Equal(["A", "a", "b"], zones.Select(z => z.Code));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Create_IsValidated()
    {
        var validator = new CreateZoneCommandValidator();

        var empty = await AgentCommissionsKit.FailuresAsync(validator, new CreateZoneCommand());
        var invalid = await AgentCommissionsKit.FailuresAsync(validator, new CreateZoneCommand
        {
            Code = Opt.S(new string('x', 41)),
            Name = Opt.S(new string('x', 161)),
            Country = Opt.S("CHE"),
            IsActive = Opt.B(null),
            Regions = Opt.L([.. Enumerable.Repeat("TI", 201)]),
        });
        var longRegion = await AgentCommissionsKit.FailuresAsync(validator, new CreateZoneCommand { Code = Opt.S("A"), Name = Opt.S("B"), Regions = Opt.L("TI", new string('x', 21)) });
        var limits = await AgentCommissionsKit.FailuresAsync(validator, new CreateZoneCommand
        {
            Code = Opt.S(new string('x', 40)),
            Name = Opt.S(new string('x', 160)),
            Country = Opt.S(null),
            Regions = Opt.L([.. Enumerable.Repeat(new string('x', 20), 200)]),
        });

        Assert.Equal(["code", "name"], empty);
        Assert.Equal(["code", "country", "is_active", "name", "regions"], invalid);
        Assert.Equal(["regions.1"], longRegion);
        Assert.Empty(limits);
    }

    [Fact]
    public async Task Update_IsValidated()
    {
        var validator = new UpdateZoneCommandValidator();

        var nothing = await AgentCommissionsKit.FailuresAsync(validator, new UpdateZoneCommand());
        var nulls = await AgentCommissionsKit.FailuresAsync(validator, new UpdateZoneCommand { Code = Opt.S(null), Name = Opt.S(" ") });
        var clears = await AgentCommissionsKit.FailuresAsync(validator, new UpdateZoneCommand { Country = Opt.S(null), Regions = Opt.L(null) });

        Assert.Empty(nothing);
        Assert.Equal(["code", "name"], nulls);
        Assert.Empty(clears);
    }

    [Fact]
    public void TheDtoAndTheFields_NeedAZone()
    {
        Assert.Throws<ArgumentNullException>(() => ZoneDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => new CreateZoneCommand().ApplyTo(null!));
    }

    private static CreateZoneCommandHandler Creator(AgentCommissionsHarness h) => new(h.Catalogue, h.Zones, h.UnitOfWork.Object);

    private static UpdateZoneCommandHandler Updater(AgentCommissionsHarness h) => new(h.Catalogue, h.UnitOfWork.Object);
}
