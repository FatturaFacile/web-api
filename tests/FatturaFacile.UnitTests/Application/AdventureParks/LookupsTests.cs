// <copyright file="LookupsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Lookups;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class LookupsTests
{
    [Fact]
    public async Task Lookups_FallBackToTheDefaultsWithoutAParkConfig()
    {
        var harness = new AdventureParksHarness();
        var handler = new GetLookupsQueryHandler(harness.Settings, harness.Catalogue);

        var dto = await handler.Handle(new GetLookupsQuery(), default);

        Assert.Equal(AdventureParksDefaults.BufferMinutes, dto.Config.BufferMinutes);
        Assert.Equal(AdventureParksDefaults.PicnicCapacity, dto.Config.PicnicCapacity);
        Assert.Equal(AdventureParksDefaults.WaiverVersionId, dto.Waiver.VersionId);
        Assert.Equal(AdventureParksDefaults.WristbandPalette, dto.WristbandColors);
        Assert.Equal(AdventureParksDefaults.SizeTable.Count, dto.Sizes.Count);
        Assert.Equal(TicketStatuses.All, dto.TicketStatuses);
        Assert.Equal(PpeCategories.All, dto.PpeCategories);
        Assert.Equal(AdventureParksDefaults.AnnualCheckItems.Count, dto.AnnualCheckItems.Count);
        Assert.Equal(AdventureParksDefaults.DailyCheckItems.Count, dto.DailyCheckItems.Count);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Lookups_UseTheParkConfigWhenThereIsOne()
    {
        var harness = new AdventureParksHarness();
        harness.Configs.Items.Add(new ParkConfig { BufferMinutes = 7, TeacherFreeRatio = 5, TeacherFreePerDisabled = 2, PicnicCapacity = 11, WaiverVersionId = "v9", WristbandPalette = ["PINK"] });
        var handler = new GetLookupsQueryHandler(harness.Settings, harness.Catalogue);

        var dto = await handler.Handle(new GetLookupsQuery(), default);

        Assert.Equal((7, 5, 2, 11), (dto.Config.BufferMinutes, dto.Config.TeacherFreeRatio, dto.Config.TeacherFreePerDisabled, dto.Config.PicnicCapacity));
        Assert.Equal("v9", dto.Waiver.VersionId);
        Assert.Equal(["PINK"], dto.WristbandColors);
    }

    [Fact]
    public async Task ParkSettings_KeepTheDefaultPaletteWhenTheConfigHasNone()
    {
        var harness = new AdventureParksHarness();
        harness.Configs.Items.Add(new ParkConfig { BufferMinutes = 3 });

        var settings = await harness.Settings.GetAsync(default);

        Assert.Equal(3, settings.BufferMinutes);
        Assert.Equal(AdventureParksDefaults.WristbandPalette, settings.WristbandPalette);
    }
}
