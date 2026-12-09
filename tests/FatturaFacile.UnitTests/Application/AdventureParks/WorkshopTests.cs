// <copyright file="WorkshopTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class WorkshopTests
{
    public static CreateWorkshopCommand NewWorkshop(string code = "pony_ride") => new()
    {
        Code = new Optional<string?>(code),
        DurationMinutes = new Optional<int?>(60),
        MaxParticipants = new Optional<int?>(10),
        PricePerStudent = new Optional<decimal?>(5.555m),
    };

    public static async Task<string[]> FailuresAsync<T>(FluentValidation.IValidator<T> validator, T command)
    {
        var result = await validator.ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }

    public static UpdateWorkshopCommandHandler Updater(AdventureParksHarness harness) =>
        new(harness.Catalogue, harness.Workshops, harness.Tenants.Object, harness.UnitOfWork.Object);

    [Fact]
    public async Task List_ShowsTheStandardWorkshopsAndTheOwnOnesInsteadOfThem_ByCode()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddWorkshop("GARDEN");
        _ = harness.AddWorkshop("BEES");
        _ = harness.AddWorkshop("BEES", own: true, configure: w => w.PricePerStudent = 9m);
        _ = harness.AddWorkshop("ZEBRA", own: true);
        var handler = new ListWorkshopsQueryHandler(harness.Catalogue);

        var list = await handler.Handle(new ListWorkshopsQuery(), default);

        Assert.Equal(["BEES", "GARDEN", "ZEBRA"], list.Select(w => w.Code));
        Assert.Equal([false, true, false], list.Select(w => w.IsStandard));
        Assert.Equal(9m, list[0].PricePerStudent);
    }

    [Fact]
    public void TheDtoNamesTheWorkshopInTheLanguageOfTheRequest()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            var workshop = new AdventureParksHarness().AddWorkshop("BEES");
            CultureInfo.CurrentUICulture = new CultureInfo("it-CH");
            var italian = WorkshopDto.From(workshop);
            CultureInfo.CurrentUICulture = new CultureInfo("de-CH");
            var german = WorkshopDto.From(workshop);

            Assert.Equal("BEES IT", italian.Name);
            Assert.Equal("BEES EN", german.Name);
            Assert.Equal(2, german.NameTranslations.Count);
            Assert.Empty(german.DescriptionTranslations);
            Assert.Throws<ArgumentNullException>(() => WorkshopDto.From(null!));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public async Task Create_UppercasesTheCodeAndRoundsThePrice()
    {
        var harness = new AdventureParksHarness();
        var handler = new CreateWorkshopCommandHandler(harness.Workshops, harness.UnitOfWork.Object);
        var command = NewWorkshop() with
        {
            NameTranslations = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Pony" }),
            IsActive = new Optional<bool?>(value: false),
        };

        var dto = await handler.Handle(command, default);

        Assert.Equal(1, harness.Saves);
        var stored = Assert.Single(harness.Workshops.Added);
        Assert.Equal("PONY_RIDE", stored.Code);
        Assert.Equal(5.56m, dto.PricePerStudent);
        Assert.Equal("Pony", dto.NameTranslations["en"]);
        Assert.False(dto.IsActive);
        Assert.Equal((60, 10), (dto.DurationMinutes, dto.MaxParticipants));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Create_RefusesTheCodeOfAnotherOwnWorkshop_ButNotTheCodeOfAStandardOne()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddWorkshop("BEES");
        _ = harness.AddWorkshop("PONY_RIDE", own: true);
        var handler = new CreateWorkshopCommandHandler(harness.Workshops, harness.UnitOfWork.Object);

        var problem = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(NewWorkshop(), default));
        var over = await handler.Handle(NewWorkshop("bees"), default);

        Assert.Equal(AdventureParksErrors.WorkshopCodeTaken, problem.Code);
        Assert.Equal("PONY_RIDE", problem.Parameters["code"]);
        Assert.Equal("BEES", over.Code);
        Assert.False(over.IsStandard);
    }

    [Fact]
    public async Task Update_ChangesTheOwnWorkshopInPlace_KeepingWhatWasNotSent()
    {
        var harness = new AdventureParksHarness();
        var own = harness.AddWorkshop("PONY", own: true);
        var command = new UpdateWorkshopCommand
        {
            Id = own.Id,
            PricePerStudent = new Optional<decimal?>(6.004m),
            NameTranslations = new Optional<IReadOnlyDictionary<string, string?>?>(value: null),
            DescriptionTranslations = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Ride" }),
            IsActive = new Optional<bool?>(value: false),
        };

        var dto = await Updater(harness).Handle(command, default);

        Assert.Equal(own.Id, dto.Id);
        Assert.Equal(6m, dto.PricePerStudent);
        Assert.Equal((90, 20), (dto.DurationMinutes, dto.MaxParticipants));
        Assert.Empty(dto.NameTranslations);
        Assert.Equal("Ride", dto.DescriptionTranslations["en"]);
        Assert.False(dto.IsActive);
        Assert.Equal(1, harness.Saves);
        Assert.Empty(harness.Workshops.Added);
    }

    [Fact]
    public async Task Update_GivesTheCompanyItsOwnCopyOfAStandardWorkshopOnce()
    {
        var harness = new AdventureParksHarness();
        var standard = harness.AddWorkshop("BEES");
        standard.DescriptionTranslations = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "About bees" };

        var first = await Updater(harness).Handle(new UpdateWorkshopCommand { Id = standard.Id, PricePerStudent = new Optional<decimal?>(9m) }, default);
        var second = await Updater(harness).Handle(new UpdateWorkshopCommand { Id = standard.Id, DurationMinutes = new Optional<int?>(100) }, default);

        var copy = Assert.Single(harness.Workshops.Added);
        Assert.Equal(copy.Id, first.Id);
        Assert.Equal(copy.Id, second.Id);
        Assert.Equal(harness.TenantId, copy.TenantId);
        Assert.Equal((9m, 100, 20), (copy.PricePerStudent, copy.DurationMinutes, copy.MaxParticipants));
        Assert.Equal("About bees", copy.DescriptionTranslations["en"]);
        Assert.Equal((7m, 90), (standard.PricePerStudent, standard.DurationMinutes));
        Assert.False(first.IsStandard);
    }

    [Fact]
    public async Task Update_NeedsAnActiveTenantToCopyAStandardWorkshop_AndAnExistingWorkshop()
    {
        var harness = new AdventureParksHarness();
        var standard = harness.AddWorkshop("BEES");
        harness.Tenants.SetupGet(t => t.TenantId).Returns((Guid?)null);

        var forbidden = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Updater(harness).Handle(new UpdateWorkshopCommand { Id = standard.Id }, default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Updater(harness).Handle(new UpdateWorkshopCommand { Id = Guid.CreateVersion7() }, default));

        Assert.Equal("tenant_context_required", forbidden.Code);
        Assert.Equal(AdventureParksErrors.WorkshopNotFound, missing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Updater(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Delete_RemovesAnOwnWorkshopThatNoBookingUses()
    {
        var harness = new AdventureParksHarness();
        var own = harness.AddWorkshop("PONY", own: true);
        var handler = new DeleteWorkshopCommandHandler(harness.Catalogue, harness.Workshops, harness.WorkshopUsage.Object, harness.UnitOfWork.Object);

        var done = await handler.Handle(new DeleteWorkshopCommand(own.Id), default);

        Assert.True(done);
        Assert.Empty(harness.Workshops.Items);
        Assert.Equal(1, harness.Saves);
    }

    [Fact]
    public async Task Delete_RefusesAStandardWorkshopABookedOneAndAnUnknownOne()
    {
        var harness = new AdventureParksHarness();
        var standard = harness.AddWorkshop("BEES");
        var booked = harness.AddWorkshop("PONY", own: true);
        harness.WorkshopUsage.Setup(u => u.IsUsedAsync(booked.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new DeleteWorkshopCommandHandler(harness.Catalogue, harness.Workshops, harness.WorkshopUsage.Object, harness.UnitOfWork.Object);

        var global = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new DeleteWorkshopCommand(standard.Id), default));
        var used = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new DeleteWorkshopCommand(booked.Id), default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteWorkshopCommand(Guid.CreateVersion7()), default));

        Assert.Equal(AdventureParksErrors.WorkshopGlobal, global.Code);
        Assert.Equal("BEES", global.Parameters["code"]);
        Assert.Equal(AdventureParksErrors.WorkshopInUse, used.Code);
        Assert.Equal("PONY", used.Parameters["code"]);
        Assert.Equal(AdventureParksErrors.WorkshopNotFound, missing.Code);
        Assert.Equal(2, harness.Workshops.Items.Count);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task TheUsageCheckerSeesAWorkshopBookedByASchool()
    {
        var harness = new AdventureParksHarness();
        var workshop = harness.AddWorkshop("PONY", own: true);
        _ = harness.AddSchoolBooking(workshops: workshop);
        var checker = new SchoolBookingUsageChecker(harness.SchoolWorkshops);

        Assert.True(await checker.IsUsedAsync(workshop.Id, default));
        Assert.False(await checker.IsUsedAsync(Guid.CreateVersion7(), default));
    }

    [Fact]
    public async Task Create_ValidatesTheCodeAndTheNumbers()
    {
        var validator = new CreateWorkshopCommandValidator();
        var invalid = NewWorkshop("a-") with
        {
            DurationMinutes = new Optional<int?>(9),
            MaxParticipants = new Optional<int?>(501),
            PricePerStudent = new Optional<decimal?>(10_000m),
            IsActive = new Optional<bool?>(value: null),
            NameTranslations = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = new string('x', 151), ["en"] = null }),
            DescriptionTranslations = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = new string('x', 2001) }),
        };

        Assert.True((await validator.ValidateAsync(NewWorkshop())).IsValid);
        Assert.True((await validator.ValidateAsync(NewWorkshop("AB") with { DurationMinutes = new Optional<int?>(10), MaxParticipants = new Optional<int?>(1), PricePerStudent = new Optional<decimal?>(0m) })).IsValid);
        Assert.True((await validator.ValidateAsync(NewWorkshop(new string('c', 40)) with { DurationMinutes = new Optional<int?>(720), MaxParticipants = new Optional<int?>(500), PricePerStudent = new Optional<decimal?>(9999m) })).IsValid);
        Assert.Equal(
            ["code", "description_translations.it", "duration_minutes", "is_active", "max_participants", "name_translations.it", "price_per_student"],
            await FailuresAsync<CreateWorkshopCommand>(validator, invalid));
        Assert.Equal(["code", "duration_minutes", "max_participants", "price_per_student"], await FailuresAsync<CreateWorkshopCommand>(validator, new CreateWorkshopCommand()));
        Assert.Equal(["code"], await FailuresAsync<CreateWorkshopCommand>(validator, NewWorkshop(new string('c', 41))));
        Assert.Equal(["price_per_student"], await FailuresAsync<CreateWorkshopCommand>(validator, NewWorkshop() with { PricePerStudent = new Optional<decimal?>(-0.01m) }));
    }

    [Fact]
    public async Task Update_ProhibitsTheCodeAndEmptyingTheNumbers()
    {
        var validator = new UpdateWorkshopCommandValidator();

        Assert.Empty(await FailuresAsync<UpdateWorkshopCommand>(validator, new UpdateWorkshopCommand()));
        Assert.Empty(await FailuresAsync<UpdateWorkshopCommand>(validator, new UpdateWorkshopCommand { Code = new Optional<string?>(value: null), IsActive = new Optional<bool?>(true) }));
        Assert.Equal(["code"], await FailuresAsync<UpdateWorkshopCommand>(validator, new UpdateWorkshopCommand { Code = new Optional<string?>("OTHER") }));
        var emptied = new UpdateWorkshopCommand { DurationMinutes = new Optional<int?>(value: null), MaxParticipants = new Optional<int?>(value: null), PricePerStudent = new Optional<decimal?>(value: null) };
        Assert.Equal(["duration_minutes", "max_participants", "price_per_student"], await FailuresAsync<UpdateWorkshopCommand>(validator, emptied));
    }
}
