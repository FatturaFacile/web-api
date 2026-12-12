// <copyright file="WmsApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms;
using FatturaFacile.Application.Wms.CarrierServices;
using FatturaFacile.Application.Wms.CartonTypes;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.DockDoors;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Wms;

public sealed class WmsApplicationTests
{
    public static IReadOnlyList<string> Fields(Action<List<ValidationFailure>> check)
    {
        var failures = new List<ValidationFailure>();
        check(failures);
        return [.. failures.Select(f => f.PropertyName)];
    }

    [Fact]
    public void TheErrors_CarryTheirCodes()
    {
        Assert.Equal(WmsErrors.DockDoorNotFoundCode, WmsErrors.DockDoorNotFound().Code);
        Assert.Equal(WmsErrors.CarrierServiceNotFoundCode, WmsErrors.CarrierServiceNotFound().Code);
        Assert.Equal(WmsErrors.CartonTypeNotFoundCode, WmsErrors.CartonTypeNotFound().Code);
        Assert.IsType<EntityNotFoundException>(WmsErrors.DockDoorNotFound());
        var below = WmsErrors.CartonMaxBelowTare();
        Assert.Equal((WmsErrors.CartonMaxBelowTareCode, "max_weight_kg"), (below.Code, below.Field));
    }

    [Theory]
    [InlineData("AB-1.x_Z", true)]
    [InlineData("bad code", false)]
    [InlineData("café", false)]
    public void TheCodeFormat_AcceptsLettersDigitsAndSeparators(string code, bool valid)
    {
        var fields = Fields(f => WmsRules.CodeFormat(f, "code", new Optional<string?>(code)));

        Assert.Equal(valid, fields.Count == 0);
        Assert.Empty(Fields(f => WmsRules.CodeFormat(f, "code", default)));
        Assert.Empty(Fields(f => WmsRules.CodeFormat(f, "code", new Optional<string?>(value: null))));
        Assert.Throws<ArgumentNullException>(() => WmsRules.CodeFormat(null!, "code", default));
    }

    [Theory]
    [InlineData("00:00", true)]
    [InlineData("17:30", true)]
    [InlineData("23:59", true)]
    [InlineData("24:00", false)]
    [InlineData("12:60", false)]
    [InlineData("7:5", false)]
    [InlineData("12-30", false)]
    [InlineData("ab:cd", false)]
    [InlineData("1a:30", false)]
    [InlineData("12:3a", false)]
    [InlineData("", false)]
    public void TheTimeOfDay_MustMatchHourAndMinute(string text, bool valid)
    {
        Assert.Equal(valid, WmsRules.ParseTime(text) is not null);
        Assert.Equal(valid, Fields(f => WmsRules.TimeOfDay(f, "cutoff_time", new Optional<string?>(text))).Count == 0);
    }

    [Fact]
    public void TheTimeOfDay_ParsesTheValueAndIgnoresAbsentOnes()
    {
        Assert.Equal(new TimeOnly(8, 5), WmsRules.ParseTime("08:05"));
        Assert.Null(WmsRules.ParseTime(null));
        Assert.Empty(Fields(f => WmsRules.TimeOfDay(f, "cutoff_time", default)));
        Assert.Empty(Fields(f => WmsRules.TimeOfDay(f, "cutoff_time", new Optional<string?>(value: null))));
        Assert.Throws<ArgumentNullException>(() => WmsRules.TimeOfDay(null!, "cutoff_time", default));
    }

    [Theory]
    [InlineData("true", true, true)]
    [InlineData("TRUE", true, true)]
    [InlineData("1", true, true)]
    [InlineData("false", true, false)]
    [InlineData("0", true, false)]
    [InlineData("maybe", false, false)]
    public void TheBooleanFilter_AcceptsTrueFalseOneAndZero(string raw, bool valid, bool flag)
    {
        Assert.Equal(valid, Fields(f => WmsRules.BooleanFilter(f, "is_active", raw)).Count == 0);
        if (valid)
        {
            Assert.Equal(flag, WmsRules.ReadBooleanFilter(raw));
        }
    }

    [Fact]
    public void TheBooleanFilter_IgnoresAnAbsentValue()
    {
        Assert.Empty(Fields(f => WmsRules.BooleanFilter(f, "is_active", null)));
        Assert.Empty(Fields(f => WmsRules.BooleanFilter(f, "is_active", string.Empty)));
        Assert.Null(WmsRules.ReadBooleanFilter(null));
        Assert.Null(WmsRules.ReadBooleanFilter(string.Empty));
        Assert.Throws<ArgumentNullException>(() => WmsRules.BooleanFilter(null!, "is_active", null));
    }

    [Fact]
    public void TheDockDoorForm_RequiresTheWarehouseAndCodeOnCreation_ButOnlySentFieldsOnChange()
    {
        var none = default(Optional<string?>);
        var bad = new Optional<string?>(new string('x', 6000));

        var creation = Fields(f => DockDoorRules.Check(f, default, none, none, none, none, creating: true));
        var invalid = Fields(f => DockDoorRules.Check(f, default, new Optional<string?>(value: null), bad, new Optional<string?>("up"), bad, creating: false));
        var untouched = Fields(f => DockDoorRules.Check(f, default, none, none, none, none, creating: false));
        var valid = Fields(f => DockDoorRules.Check(f, new Optional<Guid?>(Guid.CreateVersion7()), new Optional<string?>("D1"), new Optional<string?>("Gate"), new Optional<string?>("both"), new Optional<string?>("n"), creating: true));

        Assert.Equivalent(new[] { "warehouse_id", "code" }, creation);
        Assert.Equivalent(new[] { "code", "name", "direction", "notes" }, invalid);
        Assert.Empty(untouched);
        Assert.Empty(valid);
    }

    [Fact]
    public void TheCartonTypeForm_RequiresTheCoreFieldsOnCreation_ButOnlySentFieldsOnChange()
    {
        var creation = Fields(f => CartonTypeRules.Check(f, new CreateCartonTypeCommand(), creating: true));
        var invalid = Fields(f => CartonTypeRules.Check(
            f,
            new UpdateCartonTypeCommand(Guid.CreateVersion7())
            {
                Code = new Optional<string?>("bad code"),
                Name = new Optional<string?>(value: null),
                LengthCm = new Optional<decimal?>(0m),
                WidthCm = new Optional<decimal?>(10_000m),
                HeightCm = new Optional<decimal?>(value: null),
                TareWeightKg = new Optional<decimal?>(-1m),
                MaxWeightKg = new Optional<decimal?>(0m),
                UnitCost = new Optional<decimal?>(-1m),
            },
            creating: false));
        var untouched = Fields(f => CartonTypeRules.Check(f, new UpdateCartonTypeCommand(Guid.CreateVersion7()), creating: false));

        Assert.Equivalent(new[] { "code", "name", "length_cm", "width_cm", "height_cm", "tare_weight_kg" }, creation);
        Assert.Equivalent(new[] { "code", "name", "length_cm", "width_cm", "height_cm", "tare_weight_kg", "max_weight_kg", "unit_cost" }, invalid);
        Assert.Empty(untouched);
        Assert.Throws<ArgumentNullException>(() => CartonTypeRules.Check([], null!, creating: true));
    }

    [Fact]
    public void TheCarrierServiceForm_RequiresTheCoreFieldsOnCreation_AndChecksTheRateCard()
    {
        var creation = Fields(f => CarrierServiceRules.Check(f, new CreateCarrierServiceCommand(), creating: true));
        var invalid = Fields(f => CarrierServiceRules.Check(
            f,
            new UpdateCarrierServiceCommand(Guid.CreateVersion7())
            {
                Code = new Optional<string?>("bad code"),
                CutoffTime = new Optional<string?>("99:99"),
                VolumetricDivisor = new Optional<int?>(1),
                MaxWeightKg = new Optional<decimal?>(0m),
                TransitDays = new Optional<int?>(100),
                Currency = new Optional<string?>("EU"),
                RateCard = new Optional<IReadOnlyList<CarrierRateBandInput>?>([new CarrierRateBandInput(default, new Optional<decimal?>(0m), new Optional<decimal?>(-1m))]),
            },
            creating: false));
        var tooMany = Fields(f => CarrierServiceRules.Check(f, new UpdateCarrierServiceCommand(Guid.CreateVersion7()) { RateCard = new Optional<IReadOnlyList<CarrierRateBandInput>?>([.. Enumerable.Range(0, CarrierServiceRules.MaxRateBands + 1).Select(_ => Band())]) }, creating: false));
        var nullCard = Fields(f => CarrierServiceRules.Check(f, new UpdateCarrierServiceCommand(Guid.CreateVersion7()) { RateCard = new Optional<IReadOnlyList<CarrierRateBandInput>?>(value: null) }, creating: false));
        var untouched = Fields(f => CarrierServiceRules.Check(f, new UpdateCarrierServiceCommand(Guid.CreateVersion7()), creating: false));

        Assert.Equivalent(new[] { "code", "name", "volumetric_divisor", "currency" }, creation);
        Assert.Equivalent(new[] { "code", "cutoff_time", "volumetric_divisor", "max_weight_kg", "transit_days", "currency", "rate_card.0.zone", "rate_card.0.max_weight_kg", "rate_card.0.price" }, invalid);
        Assert.Equal(["rate_card"], tooMany);
        Assert.Empty(nullCard);
        Assert.Empty(untouched);
        Assert.Throws<ArgumentNullException>(() => CarrierServiceRules.Check([], null!, creating: true));
    }

    [Fact]
    public void TheCarrierServiceTerms_FillTheDefaultsOnCreation_AndKeepUnsentValuesOnChange()
    {
        var created = CarrierServiceTermsReader.ForCreate(new CreateCarrierServiceCommand
        {
            Code = new Optional<string?>("EXP"),
            Name = new Optional<string?>("Express"),
            VolumetricDivisor = new Optional<int?>(5000),
            Currency = new Optional<string?>("EUR"),
        });

        Assert.Equal(("EXP", null, 5000, true, 0), (created.Code, created.CutoffTime, created.VolumetricDivisor, created.IsActive, created.RateCard.Count));

        var service = new CarrierService(Guid.CreateVersion7(), new CarrierServiceTerms { Code = "EXP", Name = "Express", CutoffTime = new TimeOnly(9, 0), VolumetricDivisor = 5000, MaxWeightKg = 3m, TransitDays = 1, TrackingUrlTemplate = "u", Currency = "EUR", RateCard = [new CarrierRateBand("EU", 1m, 1m)] });
        var untouched = CarrierServiceTermsReader.ForUpdate(service, new UpdateCarrierServiceCommand(service.Id));
        var changed = CarrierServiceTermsReader.ForUpdate(service, new UpdateCarrierServiceCommand(service.Id)
        {
            CutoffTime = new Optional<string?>("10:15"),
            MaxWeightKg = new Optional<decimal?>(value: null),
            TransitDays = new Optional<int?>(value: null),
            TrackingUrlTemplate = new Optional<string?>(value: null),
            RateCard = new Optional<IReadOnlyList<CarrierRateBandInput>?>(value: null),
            IsActive = new Optional<bool?>(false),
        });

        Assert.Equal(("EXP", new TimeOnly(9, 0), 3m, 1, "u", 1, true), (untouched.Code, untouched.CutoffTime, untouched.MaxWeightKg, untouched.TransitDays, untouched.TrackingUrlTemplate, untouched.RateCard.Count, untouched.IsActive));
        Assert.Equal((new TimeOnly(10, 15), null, null, null, 0, false), (changed.CutoffTime, changed.MaxWeightKg, changed.TransitDays, changed.TrackingUrlTemplate, changed.RateCard.Count, changed.IsActive));
        Assert.Throws<ArgumentNullException>(() => CarrierServiceTermsReader.ForCreate(null!));
        Assert.Throws<ArgumentNullException>(() => CarrierServiceTermsReader.ForUpdate(null!, new UpdateCarrierServiceCommand(service.Id)));
        Assert.Throws<ArgumentNullException>(() => CarrierServiceTermsReader.ForUpdate(service, null!));
    }

    [Fact]
    public void TheCartonTypePresenter_ShowsEveryField()
    {
        var carton = new CartonType("BOX", "Box", (1m, 2m, 3m), (0.5m, 9m), 1.5m, isActive: true);

        var dto = CartonTypePresenter.Present(carton);

        Assert.Equal((carton.Id, "BOX", 1m, 2m, 3m, 0.5m, 9m, 1.5m, true), (dto.Id, dto.Code, dto.LengthCm, dto.WidthCm, dto.HeightCm, dto.TareWeightKg, dto.MaxWeightKg, dto.UnitCost, dto.IsActive));
        Assert.Throws<ArgumentNullException>(() => CartonTypePresenter.Present(null!));
    }

    [Fact]
    public async Task TheListFilters_AreValidated()
    {
        var doors = new ListDockDoorsQueryValidator();
        var carriers = new ListCarrierServicesQueryValidator();
        var cartons = new ListCartonTypesQueryValidator();
        var grid = new GridRequest();
        var id = Guid.CreateVersion7().ToString();

        Assert.True((await doors.ValidateAsync(new ListDockDoorsQuery(grid, id, "inbound", "true", "abc"))).IsValid);
        Assert.True((await doors.ValidateAsync(new ListDockDoorsQuery(grid, null, null, null, null))).IsValid);
        Assert.Equivalent(new[] { "warehouse_id", "direction", "is_active", "search" }, (await doors.ValidateAsync(new ListDockDoorsQuery(grid, "x", "up", "maybe", new string('s', 101)))).Errors.Select(e => e.PropertyName));
        Assert.True((await carriers.ValidateAsync(new ListCarrierServicesQuery(grid, id, "abc"))).IsValid);
        Assert.Equivalent(new[] { "shipping_carrier_id", "search" }, (await carriers.ValidateAsync(new ListCarrierServicesQuery(grid, "x", new string('s', 101)))).Errors.Select(e => e.PropertyName));
        Assert.True((await cartons.ValidateAsync(new ListCartonTypesQuery(grid, "0", "abc"))).IsValid);
        Assert.Equivalent(new[] { "is_active", "search" }, (await cartons.ValidateAsync(new ListCartonTypesQuery(grid, "maybe", new string('s', 101)))).Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void TheRegistration_AddsTheReadersAndLookups()
    {
        var services = new ServiceCollection();

        var returned = services.AddWms();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(DockDoorReader));
        Assert.Contains(services, d => d.ServiceType == typeof(DockDoorLookups));
        Assert.Contains(services, d => d.ServiceType == typeof(CarrierServiceReader));
        Assert.Contains(services, d => d.ServiceType == typeof(CarrierServiceLookups));
        Assert.Contains(services, d => d.ServiceType == typeof(CartonTypeLookups));
        Assert.Throws<ArgumentNullException>(() => WmsRegistration.AddWms(null!));
    }

    private static CarrierRateBandInput Band() => new(new Optional<string?>("Z"), new Optional<decimal?>(1m), new Optional<decimal?>(1m));
}
