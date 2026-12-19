// <copyright file="AnalyticalDriverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Drivers;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AnalyticalAccounting;

/// <summary>The allocation drivers and their values: the rules of the forms, the system drivers and the handlers.</summary>
public sealed class AnalyticalDriverTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AnalyticalAccountingMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public void SystemDrivers_AreTheFiveEveryCompanyStartsWith_AndOnlyTheMissingOnesAreBuilt()
    {
        var all = SystemDrivers.Missing(new HashSet<string>(StringComparer.Ordinal));
        var some = SystemDrivers.Missing(new HashSet<string>(["AREA_SQM", "MACHINE_HOURS"], StringComparer.Ordinal));

        Assert.Equal(["AREA_SQM", "HEADCOUNT_FTE", "MACHINE_HOURS", "REVENUE_VOLUME", "FIXED_PERCENTAGE"], SystemDrivers.Codes);
        Assert.Equal(5, all.Count);
        Assert.All(all, d => Assert.True(d.IsSystem && d.IsActive && string.Equals(d.Code, d.DriverType, StringComparison.Ordinal)));
        Assert.Equal(["HEADCOUNT_FTE", "REVENUE_VOLUME", "FIXED_PERCENTAGE"], some.Select(d => d.Code));
        Assert.Empty(SystemDrivers.Missing(new HashSet<string>(SystemDrivers.Codes, StringComparer.Ordinal)));
        Assert.Throws<ArgumentNullException>(() => SystemDrivers.Missing(null!));
    }

    [Fact]
    public void DriverRules_CheckTheFormAndCopyTheFieldsThatWereSent()
    {
        var failures = new List<ValidationFailure>();
        DriverRules.Check(failures, new CreateDriverCommand());
        Assert.Equal(["code", "name", "driver_type"], failures.Select(f => f.PropertyName));

        failures.Clear();
        DriverRules.Check(failures, new CreateDriverCommand { Code = Text(new string('c', 41)), Name = Text(new string('n', 161)), DriverType = Text("OTHER"), Unit = Text(new string('u', 25)) });
        Assert.Equal(["code", "name", "driver_type", "unit"], failures.Select(f => f.PropertyName));

        var custom = new AllocationDriver();
        DriverRules.Apply(custom, new CreateDriverCommand { Code = Text("KWH"), Name = Text("Energy"), DriverType = Text("CUSTOM"), Unit = Text("kWh"), IsActive = new Optional<bool?>(false) });
        Assert.Equal(("KWH", "Energy", "CUSTOM", "kWh", false), (custom.Code, custom.Name, custom.DriverType, custom.Unit, custom.IsActive));

        DriverRules.Apply(custom, new CreateDriverCommand { Code = Text("KWH2"), Name = Text("Energy 2"), DriverType = Text("AREA_SQM"), IsActive = new Optional<bool?>(value: null) });
        Assert.Equal(("KWH2", "Energy 2", "AREA_SQM", "kWh", false), (custom.Code, custom.Name, custom.DriverType, custom.Unit, custom.IsActive));

        var system = new AllocationDriver { Code = "AREA_SQM", DriverType = "AREA_SQM", IsSystem = true };
        DriverRules.Apply(system, new CreateDriverCommand { Code = Text("HACKED"), Name = Text("Renamed"), DriverType = Text("CUSTOM"), Unit = new Optional<string?>(value: null) });
        Assert.Equal(("AREA_SQM", "AREA_SQM", "Renamed", null, true), (system.Code, system.DriverType, system.Name, system.Unit, system.IsActive));

        Assert.Throws<ArgumentNullException>(() => DriverRules.Check(failures, null!));
        Assert.Throws<ArgumentNullException>(() => DriverRules.Apply(null!, new CreateDriverCommand()));
        Assert.Throws<ArgumentNullException>(() => DriverRules.Apply(custom, null!));
    }

    [Fact]
    public async Task DriverRules_RefuseACodeThatIsTaken_UnlessItIsTheOwn()
    {
        var drivers = new Mock<IRepository<AllocationDriver>>();
        _ = drivers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AllocationDriver, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var lookups = new DriverLookups(drivers.Object);
        var failures = new List<ValidationFailure>();

        await DriverRules.CheckLookupsAsync(failures, new CreateDriverCommand { Code = Text("KWH") }, null, lookups, CancellationToken.None);
        await DriverRules.CheckLookupsAsync(failures, new CreateDriverCommand(), null, lookups, CancellationToken.None);
        await DriverRules.CheckLookupsAsync(failures, new CreateDriverCommand { Code = Text(new string('c', 41)) }, Guid.NewGuid(), lookups, CancellationToken.None);

        Assert.Equal(["code"], failures.Select(f => f.PropertyName));
        await Assert.ThrowsAsync<ArgumentNullException>(() => DriverRules.CheckLookupsAsync(failures, null!, null, lookups, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => DriverRules.CheckLookupsAsync(failures, new CreateDriverCommand(), null, null!, CancellationToken.None));
        Assert.True(await lookups.CodeTakenAsync("KWH", Guid.NewGuid(), CancellationToken.None));
    }

    [Theory]
    [InlineData("2027-01", true)]
    [InlineData("2027-12", true)]
    [InlineData("2027-00", false)]
    [InlineData("2027-13", false)]
    [InlineData("2027-1", false)]
    [InlineData("2027/03", false)]
    [InlineData("20a7-03", false)]
    [InlineData("", false)]
    public void Period_IsAMonthWrittenAsYearDashMonth(string text, bool valid) =>
        Assert.Equal(valid, DriverValueRules.IsPeriod(text));

    [Fact]
    public void ValueRules_CheckThePeriodAndEveryRow()
    {
        var failures = new List<ValidationFailure>();
        DriverValueRules.Check(failures, new SaveDriverValuesCommand());
        Assert.Equal(["period_key", "values"], failures.Select(f => f.PropertyName));

        failures.Clear();
        DriverValueRules.Check(failures, new SaveDriverValuesCommand { PeriodKey = Text("2027-13"), Values = new Optional<IReadOnlyList<DriverValueInput>?>(value: null) });
        Assert.Equal(["period_key", "values"], failures.Select(f => f.PropertyName));

        failures.Clear();
        DriverValueRules.Check(failures, new SaveDriverValuesCommand { PeriodKey = Text("2027-03"), Values = new Optional<IReadOnlyList<DriverValueInput>?>([]) });
        Assert.Equal(["values"], failures.Select(f => f.PropertyName));

        failures.Clear();
        DriverValueRules.Check(failures, new SaveDriverValuesCommand { PeriodKey = Text("2027-03"), Values = new Optional<IReadOnlyList<DriverValueInput>?>([new DriverValueInput(null, -1m), new DriverValueInput(Guid.NewGuid(), 100_000_000_000_000m), new DriverValueInput(Guid.NewGuid(), 5m)]) });
        Assert.Equal(["values.0.analytical_center_id", "values.0.value", "values.1.value"], failures.Select(f => f.PropertyName));

        Assert.Throws<ArgumentNullException>(() => DriverValueRules.Check(failures, null!));
        Assert.Throws<ArgumentNullException>(() => DriverValueRules.IsPeriod(null!));
    }

    [Fact]
    public async Task ValueRules_CheckTheCentersOfTheRows()
    {
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        _ = centers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var lookups = new CenterLookups(centers.Object, new StubProjectLookup());
        var unknown = Guid.NewGuid();
        var body = new SaveDriverValuesCommand { Values = new Optional<IReadOnlyList<DriverValueInput>?>([new DriverValueInput(unknown, 1m), new DriverValueInput(null, 1m), new DriverValueInput(unknown, 2m)]) };
        var failures = new List<ValidationFailure>();

        await DriverValueRules.CheckLookupsAsync(failures, body, lookups, CancellationToken.None);
        await DriverValueRules.CheckLookupsAsync(failures, new SaveDriverValuesCommand(), lookups, CancellationToken.None);

        Assert.Equal(["values.0.analytical_center_id", "values.2.analytical_center_id"], failures.Select(f => f.PropertyName));
        centers.Verify(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => DriverValueRules.CheckLookupsAsync(null!, body, lookups, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => DriverValueRules.CheckLookupsAsync(failures, null!, lookups, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => DriverValueRules.CheckLookupsAsync(failures, body, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_IsRefused_ForASystemDriverAndAMissingOne()
    {
        var system = new AllocationDriver { IsSystem = true };
        var custom = new AllocationDriver();
        var drivers = new Mock<IRepository<AllocationDriver>>();
        _ = drivers.Setup(r => r.GetByIdAsync(system.Id, It.IsAny<CancellationToken>())).ReturnsAsync(system);
        _ = drivers.Setup(r => r.GetByIdAsync(custom.Id, It.IsAny<CancellationToken>())).ReturnsAsync(custom);
        var handler = new DeleteDriverCommandHandler(drivers.Object, Mock.Of<IUnitOfWork>());

        var refused = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new DeleteDriverCommand(system.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteDriverCommand(Guid.NewGuid()), CancellationToken.None));
        var deleted = await handler.Handle(new DeleteDriverCommand(custom.Id), CancellationToken.None);

        Assert.Equal("analytical_driver_system_delete", refused.Code);
        Assert.True(deleted);
        drivers.Verify(r => r.Remove(custom), Times.Once);
        drivers.Verify(r => r.Remove(system), Times.Never);
    }

    [Fact]
    public async Task SaveValues_UpdatesTheExistingRowsAndAddsTheNewOnes()
    {
        var driver = new AllocationDriver();
        var existing = new DriverValue { AllocationDriverId = driver.Id, AnalyticalCenterId = Guid.NewGuid(), PeriodKey = "2027-03", Value = 1m };
        var added = Guid.NewGuid();
        var drivers = new Mock<IRepository<AllocationDriver>>();
        _ = drivers.Setup(r => r.GetByIdAsync(driver.Id, It.IsAny<CancellationToken>())).ReturnsAsync(driver);
        var values = new Mock<IRepository<DriverValue>>();
        _ = values.Setup(r => r.ListAsync(It.IsAny<Expression<Func<DriverValue, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([existing]);
        var handler = new SaveDriverValuesCommandHandler(drivers.Object, values.Object, Mock.Of<IUnitOfWork>(), Mapper);
        var command = new SaveDriverValuesCommand
        {
            DriverId = driver.Id,
            PeriodKey = Text("2027-03"),
            Values = new Optional<IReadOnlyList<DriverValueInput>?>([new DriverValueInput(existing.AnalyticalCenterId, 2.123456m), new DriverValueInput(added, 3m), new DriverValueInput(added, 4m)]),
        };

        var saved = await handler.Handle(command, CancellationToken.None);

        Assert.Equal([2.1235m, 4m, 4m], saved.Select(v => v.Value));
        Assert.Equal(saved[1].Id, saved[2].Id);
        values.Verify(r => r.Update(existing), Times.Once);
        values.Verify(r => r.AddAsync(It.Is<DriverValue>(v => v.AnalyticalCenterId == added), It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(command with { DriverId = Guid.NewGuid() }, CancellationToken.None));
    }

    [Fact]
    public async Task Handlers_RefuseANullRequest()
    {
        var drivers = Mock.Of<IRepository<AllocationDriver>>();
        var values = Mock.Of<IRepository<DriverValue>>();
        var unitOfWork = Mock.Of<IUnitOfWork>();
        var grid = Mock.Of<IGridQuery>();
        var token = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreateDriverCommandHandler(drivers, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateDriverCommandHandler(drivers, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteDriverCommandHandler(drivers, unitOfWork).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListDriversQueryHandler(drivers, unitOfWork, grid, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListDriverValuesQueryHandler(drivers, values, grid, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new SaveDriverValuesCommandHandler(drivers, values, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new UpdateDriverCommandHandler(drivers, unitOfWork, Mapper).Handle(new UpdateDriverCommand { Id = Guid.NewGuid() }, token));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new ListDriverValuesQueryHandler(drivers, values, grid, Mapper).Handle(new ListDriverValuesQuery(Guid.NewGuid(), null, new GridRequest(1, 25)), token));
    }

    private static Optional<string?> Text(string value) => new(value);
}
