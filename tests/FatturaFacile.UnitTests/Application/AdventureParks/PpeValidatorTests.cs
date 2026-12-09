// <copyright file="PpeValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class PpeValidatorTests
{
    public static CreatePpeCommand Valid() => new()
    {
        SerialCode = new Optional<string?>("HEL-1"),
        Category = new Optional<string?>(PpeCategories.Helmet),
        ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2030, 1, 1)),
    };

    public static async Task<string[]> FailuresAsync<T>(IValidator<T> validator, T command)
    {
        var result = await validator.ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }

    [Fact]
    public async Task Create_AcceptsTheSmallestValidItemAndTheBoundariesOfEveryRange()
    {
        var validator = new CreatePpeCommandValidator();
        var boundaries = Valid() with
        {
            MinHeightCm = new Optional<int?>(30),
            MaxHeightCm = new Optional<int?>(260),
            MinWeightKg = new Optional<int?>(1),
            MaxWeightKg = new Optional<int?>(320),
            RentalCycleCount = new Optional<int?>(0),
            CumulativeUsageHours = new Optional<decimal?>(99_999_999.99m),
            Size = new Optional<string?>(PpeSizes.Baby),
            Status = new Optional<string?>(PpeStatuses.Decommissioned),
            Brand = new Optional<string?>(new string('b', 100)),
            Model = new Optional<string?>(new string('m', 100)),
            BatchNumber = new Optional<string?>(new string('n', 60)),
            Notes = new Optional<string?>(new string('x', 2000)),
        };

        Assert.True((await validator.ValidateAsync(Valid())).IsValid);
        Assert.True((await validator.ValidateAsync(boundaries)).IsValid);
        Assert.True((await validator.ValidateAsync(Valid() with { MinHeightCm = new Optional<int?>(150), MaxHeightCm = new Optional<int?>(150) })).IsValid);
    }

    [Fact]
    public async Task Create_RequiresTheSerialCodeTheCategoryAndTheEndOfTheLifespan()
    {
        var failures = await FailuresAsync<CreatePpeCommand>(new CreatePpeCommandValidator(), new CreatePpeCommand());
        var blank = await FailuresAsync<CreatePpeCommand>(new CreatePpeCommandValidator(), Valid() with { SerialCode = new Optional<string?>("  ") });

        Assert.Equal(["category", "manufacturer_max_lifespan_date", "serial_code"], failures);
        Assert.Equal(["serial_code"], blank);
    }

    [Fact]
    public async Task Create_RefusesValuesOutOfTheirRanges()
    {
        var command = Valid() with
        {
            Category = new Optional<string?>("NOPE"),
            Size = new Optional<string?>("HUGE"),
            Status = new Optional<string?>("Z"),
            MinHeightCm = new Optional<int?>(29),
            MaxHeightCm = new Optional<int?>(261),
            MinWeightKg = new Optional<int?>(0),
            MaxWeightKg = new Optional<int?>(321),
            RentalCycleCount = new Optional<int?>(-1),
            CumulativeUsageHours = new Optional<decimal?>(-0.01m),
            Brand = new Optional<string?>(new string('b', 101)),
            Model = new Optional<string?>(new string('m', 101)),
            BatchNumber = new Optional<string?>(new string('n', 61)),
            Notes = new Optional<string?>(new string('x', 2001)),
            SerialCode = new Optional<string?>(new string('s', 61)),
        };

        var failures = await FailuresAsync<CreatePpeCommand>(new CreatePpeCommandValidator(), command);

        Assert.Equal(
            ["batch_number", "brand", "category", "cumulative_usage_hours", "max_height_cm", "max_weight_kg", "min_height_cm", "min_weight_kg", "model", "notes", "rental_cycle_count", "serial_code", "size", "status"],
            failures);
    }

    [Fact]
    public async Task Create_RefusesTooManyUsageHoursAndAnInvertedRange()
    {
        var validator = new CreatePpeCommandValidator();

        var hours = await FailuresAsync<CreatePpeCommand>(validator, Valid() with { CumulativeUsageHours = new Optional<decimal?>(100_000_000m) });
        var heights = await FailuresAsync<CreatePpeCommand>(validator, Valid() with { MinHeightCm = new Optional<int?>(150), MaxHeightCm = new Optional<int?>(149) });
        var weights = await FailuresAsync<CreatePpeCommand>(validator, Valid() with { MinWeightKg = new Optional<int?>(90), MaxWeightKg = new Optional<int?>(80) });
        var onlyMaximum = await FailuresAsync<CreatePpeCommand>(validator, Valid() with { MaxHeightCm = new Optional<int?>(100) });

        Assert.Equal(["cumulative_usage_hours"], hours);
        Assert.Equal(["max_height_cm"], heights);
        Assert.Equal(["max_weight_kg"], weights);
        Assert.Empty(onlyMaximum);
    }

    [Fact]
    public async Task Update_AcceptsAnEmptyChange_ButNotEmptyingTheRequiredFields()
    {
        var validator = new UpdatePpeCommandValidator();

        var none = await FailuresAsync<UpdatePpeCommand>(validator, new UpdatePpeCommand());
        var emptied = await FailuresAsync<UpdatePpeCommand>(
            validator,
            new UpdatePpeCommand
            {
                SerialCode = new Optional<string?>(value: null),
                Category = new Optional<string?>(value: null),
                ManufacturerMaxLifespanDate = new Optional<DateOnly?>(value: null),
            });
        var cleared = await FailuresAsync<UpdatePpeCommand>(
            validator,
            new UpdatePpeCommand { Brand = new Optional<string?>(value: null), MinHeightCm = new Optional<int?>(value: null), Size = new Optional<string?>(value: null) });

        Assert.Empty(none);
        Assert.Equal(["category", "manufacturer_max_lifespan_date", "serial_code"], emptied);
        Assert.Empty(cleared);
    }

    [Theory]
    [InlineData("AD", 1, true)]
    [InlineData("A-1-B", 500, true)]
    [InlineData("-A", 10, false)]
    [InlineData("A_B", 10, false)]
    [InlineData("A B", 10, false)]
    [InlineData("A\n", 10, false)]
    [InlineData("AD", 0, false)]
    [InlineData("AD", 501, false)]
    public async Task Batch_ChecksThePrefixPatternAndTheCount(string prefix, int count, bool valid)
    {
        var command = new CreatePpeBatchCommand
        {
            Prefix = new Optional<string?>(prefix),
            Count = new Optional<int?>(count),
            Category = new Optional<string?>(PpeCategories.Harness),
            ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2030, 1, 1)),
        };

        Assert.Equal(valid, (await new CreatePpeBatchCommandValidator().ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Batch_RequiresThePrefixTheCountTheCategoryAndTheLifespan_AndLimitsThePrefixLength()
    {
        var validator = new CreatePpeBatchCommandValidator();

        var empty = await FailuresAsync<CreatePpeBatchCommand>(validator, new CreatePpeBatchCommand());
        var longPrefix = await FailuresAsync<CreatePpeBatchCommand>(
            validator,
            new CreatePpeBatchCommand
            {
                Prefix = new Optional<string?>(new string('a', 31)),
                Count = new Optional<int?>(1),
                Category = new Optional<string?>(PpeCategories.Harness),
                ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2030, 1, 1)),
            });

        Assert.Equal(["category", "count", "manufacturer_max_lifespan_date", "prefix"], empty);
        Assert.Equal(["prefix"], longPrefix);
    }

    [Fact]
    public async Task List_ChecksTheFiltersAndTheSearchLength()
    {
        var validator = new ListPpeQueryValidator();

        Assert.True((await validator.ValidateAsync(new ListPpeQuery(null, null, null, null))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListPpeQuery(string.Empty, string.Empty, string.Empty, new string('a', 100)))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListPpeQuery(PpeCategories.Pulley, PpeSizes.Xl, PpeStatuses.InUse, "x"))).IsValid);
        Assert.Equal(["category", "search", "size", "status"], await FailuresAsync(validator, new ListPpeQuery("NOPE", "HUGE", "Z", new string('a', 101))));
    }

    [Fact]
    public async Task Inspection_NeedsTheLicenseNumberOfTheCompetentPersonOnlyForTheAnnualOne()
    {
        var validator = new RecordPpeInspectionCommandValidator();
        var daily = new RecordPpeInspectionCommand { InspectionType = InspectionTypes.DailyVisual, Outcome = InspectionOutcomes.Pass, InspectedOn = new DateOnly(2026, 6, 15) };

        Assert.True((await validator.ValidateAsync(daily)).IsValid);
        Assert.Equal(["inspector_license_number"], await FailuresAsync<RecordPpeInspectionCommand>(validator, daily with { InspectionType = InspectionTypes.AnnualEn365 }));
        Assert.True((await validator.ValidateAsync(daily with { InspectionType = InspectionTypes.AnnualEn365, InspectorLicenseNumber = "CP-1" })).IsValid);
        Assert.Equal(["inspector_license_number"], await FailuresAsync<RecordPpeInspectionCommand>(validator, daily with { InspectorLicenseNumber = new string('l', 61) }));
    }

    [Fact]
    public async Task Inspection_RefusesInvalidFieldsAndChecklists()
    {
        var validator = new RecordPpeInspectionCommandValidator();
        var empty = await FailuresAsync<RecordPpeInspectionCommand>(validator, new RecordPpeInspectionCommand());
        var invalid = await FailuresAsync<RecordPpeInspectionCommand>(
            validator,
            new RecordPpeInspectionCommand
            {
                InspectionType = "X",
                Outcome = "Y",
                InspectedOn = new DateOnly(2026, 6, 15),
                InspectorName = new string('n', 151),
                Signature = new string('s', 700_001),
                Notes = new string('x', 2001),
                NextDueDate = new DateOnly(2026, 6, 14),
                Checklist = [new ChecklistItemInput(null, null), new ChecklistItemInput(new string('k', 61), Ok: true), new ChecklistItemInput("fine", Ok: false)],
            });
        var tooLong = await FailuresAsync<RecordPpeInspectionCommand>(
            validator,
            new RecordPpeInspectionCommand
            {
                InspectionType = InspectionTypes.Incident,
                Outcome = InspectionOutcomes.Fail,
                InspectedOn = new DateOnly(2026, 6, 15),
                Checklist = [.. Enumerable.Range(0, 51).Select(_ => new ChecklistItemInput("k", Ok: true))],
            });
        var sameDay = await validator.ValidateAsync(new RecordPpeInspectionCommand { InspectionType = InspectionTypes.Incident, Outcome = InspectionOutcomes.Fail, InspectedOn = new DateOnly(2026, 6, 15), NextDueDate = new DateOnly(2026, 6, 15) });

        Assert.Equal(["inspected_on", "inspection_type", "outcome"], empty);
        Assert.Equal(
            ["checklist.0.key", "checklist.0.ok", "checklist.1.key", "inspection_type", "inspector_name", "next_due_date", "notes", "outcome", "signature"],
            invalid);
        Assert.Equal(["checklist"], tooLong);
        Assert.True(sameDay.IsValid);
    }
}
