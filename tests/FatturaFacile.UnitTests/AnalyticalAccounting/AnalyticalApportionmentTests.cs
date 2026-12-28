// <copyright file="AnalyticalApportionmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Reports;
using FatturaFacile.Application.AnalyticalAccounting.Runs;
using FatturaFacile.Application.AnalyticalAccounting.Schedules;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AnalyticalAccounting;

/// <summary>The step-down engine, the schedule and report forms, the stored JSON and the usage sources of the apportionment runs.</summary>
public sealed class AnalyticalApportionmentTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AnalyticalAccountingMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public void Engine_SplitsEveryPoolWithTheLargestRemainder_AndClosesTheSenders()
    {
        var (aux, a, b, c) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var centers = new Dictionary<Guid, StepDownCenter>
        {
            [aux] = new(null, true, "AUXILIARY"),
            [a] = new(null, true, "PRODUCTION"),
            [b] = new(null, true, "PRODUCTION"),
            [c] = new(null, false, "PRODUCTION"),
        };
        var steps = new List<StepDownStep>
        {
            new(2, a, "CUSTOM", false, [], null, [new(b, 1m), new(aux, 3m), new(c, 9m)]),
            new(1, aux, "CUSTOM", false, [], null, [new(a, 1m), new(b, 1m), new(c, 7m)]),
        };

        var result = StepDownEngine.Run(steps, new Dictionary<Guid, long> { [aux] = 1001, [a] = 500 }, centers);

        Assert.Equal([1, 2], result.Steps.Select(s => s.StepOrder));
        Assert.Equal((2002L, 2002L, 0L), (result.TotalPoolCents, result.TotalAllocatedCents, result.UnallocatedCents));
        var first = result.Allocations.Where(x => x.StepOrder == 1).ToList();
        Assert.Equal([501L, 500L], first.Select(x => x.AllocatedCents));
        Assert.Equal([0L, -1L], first.Select(x => x.RoundingAdjustmentCents));
        Assert.Equal(0.5m, first[0].ShareRatio);
        Assert.Equal(2m, first[0].DriverTotal);
        Assert.Equal(1001L + 500L, result.FinalBalances[b]);
        Assert.Equal(0L, result.FinalBalances[a]);
        Assert.Contains(result.Warnings, w => string.Equals(w.Code, "CLOSED_RECEIVER_EXCLUDED", StringComparison.Ordinal) && w.StepOrder == 2);
        Assert.Equal(result.Allocations.Sum(x => x.AllocatedCents), result.TotalAllocatedCents);
    }

    [Fact]
    public void Engine_SkipsEmptyPoolsAndSteps_WithoutReceivers()
    {
        var (a, b, c) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var centers = new Dictionary<Guid, StepDownCenter> { [a] = new(null, true, "X"), [b] = new(null, true, "X"), [c] = new(null, true, "Y") };
        var steps = new List<StepDownStep>
        {
            new(1, a, "CUSTOM", false, [], null, [new(b, 1m)]),
            new(2, b, "CUSTOM", false, [], new StepDownTargetFilter([c], ["X"]), [new(c, 1m)]),
            new(3, c, "CUSTOM", false, [], new StepDownTargetFilter([], []), [new(Guid.NewGuid(), -2m), new(Guid.NewGuid(), 0m)]),
        };

        var result = StepDownEngine.Run(steps, new Dictionary<Guid, long> { [c] = 50 }, centers);

        Assert.Equal(["EMPTY_POOL", "EMPTY_POOL", "ZERO_DRIVER_TOTAL"], result.Warnings.Select(w => w.Code));
        Assert.Equal(["SKIPPED", "SKIPPED", "SKIPPED"], result.Steps.Select(s => s.Status));
        Assert.Equal((50L, 0L, 50L), (result.TotalPoolCents, result.TotalAllocatedCents, result.UnallocatedCents));
        Assert.Empty(result.Allocations);
    }

    [Fact]
    public void Engine_FiltersTheReceiversByCenterAndCategory()
    {
        var (aux, a, b) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var centers = new Dictionary<Guid, StepDownCenter> { [aux] = new(null, true, "AUX"), [a] = new(null, true, "P"), [b] = new(null, true, "Q") };
        var weights = new List<StepDownWeight> { new(a, 1m), new(b, 1m) };

        var byCategory = StepDownEngine.Run([new(1, aux, "CUSTOM", false, [], new StepDownTargetFilter(null, ["Q"]), weights)], new Dictionary<Guid, long> { [aux] = 100 }, centers);
        var byCenter = StepDownEngine.Run([new(1, aux, "CUSTOM", false, [], new StepDownTargetFilter([a], null), weights)], new Dictionary<Guid, long> { [aux] = 100 }, centers);
        var unknown = StepDownEngine.Run([new(1, aux, "CUSTOM", false, [], new StepDownTargetFilter(null, ["Z"]), [new(Guid.NewGuid(), 1m)])], new Dictionary<Guid, long> { [aux] = 100 }, centers);

        Assert.Equal([b], byCategory.Allocations.Select(x => x.TargetCenterId));
        Assert.Equal([a], byCenter.Allocations.Select(x => x.TargetCenterId));
        Assert.Empty(unknown.Allocations);
    }

    [Fact]
    public void Engine_SendsTheWholeSubtree_AndFixedPercentages()
    {
        var (root, child, a, b) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var centers = new Dictionary<Guid, StepDownCenter>
        {
            [root] = new(null, true, "AUX"),
            [child] = new(root, true, "AUX"),
            [a] = new(null, true, "P"),
            [b] = new(null, true, "P"),
        };
        var step = new StepDownStep(1, root, "FIXED_PERCENTAGE", IncludeDescendants: true, [new(a, 33.33339m), new(b, 66.6667m)], null, []);

        var result = StepDownEngine.Run([step], new Dictionary<Guid, long> { [root] = 100, [child] = 51 }, centers);

        Assert.Equal(151L, result.TotalPoolCents);
        Assert.Equal([50L, 101L], result.Allocations.Select(x => x.AllocatedCents));
        Assert.Equal(0L, result.FinalBalances[child]);
    }

    [Fact]
    public void Engine_RefusesACascadeThatBreaksTheStepDownRule()
    {
        var (a, b) = (Guid.NewGuid(), Guid.NewGuid());
        var centers = new Dictionary<Guid, StepDownCenter> { [a] = new(null, true, "X"), [b] = new(null, true, "X") };
        var direct = new Dictionary<Guid, long> { [a] = 10 };

        Assert.Equal("analytical_run_duplicate_order", Code(() => StepDownEngine.Run([new(1, a, "CUSTOM", false, [], null, []), new(1, b, "CUSTOM", false, [], null, [])], direct, centers)));
        Assert.Equal("analytical_run_sender_repeated", Code(() => StepDownEngine.Run([new(1, a, "CUSTOM", false, [], null, []), new(2, a, "CUSTOM", false, [], null, [])], direct, centers)));
        Assert.Equal("analytical_run_fixed_sum", Code(() => StepDownEngine.Run([new(1, a, "FIXED_PERCENTAGE", false, [new(b, 50m)], null, [])], direct, centers)));
        Assert.Equal("analytical_run_fixed_target_closed", Code(() => StepDownEngine.Run([new(1, a, "FIXED_PERCENTAGE", false, [new(a, 100m)], null, [])], direct, centers)));
        Assert.Equal("analytical_run_center_closed", Code(() => StepDownEngine.Run([new(1, b, "CUSTOM", false, [], null, []), new(2, a, "CUSTOM", IncludeDescendants: true, [], null, [])], direct, new Dictionary<Guid, StepDownCenter> { [a] = new(null, true, "X"), [b] = new(a, true, "X") })));
        Assert.Throws<ArgumentNullException>(() => StepDownEngine.Run(null!, direct, centers));
        Assert.Throws<ArgumentNullException>(() => StepDownEngine.Run([], null!, centers));
        Assert.Throws<ArgumentNullException>(() => StepDownEngine.Run([], direct, null!));
    }

    [Fact]
    public void Money_TruncatesAndComputesPercentages()
    {
        Assert.Equal(1.2345m, AnalyticalMoney.Truncate(1.234599m, 4));
        Assert.Equal(-1.23m, AnalyticalMoney.Truncate(-1.239m, 2));
        Assert.Equal(66.67m, AnalyticalMoney.Percent(2m, 3m));
        Assert.Equal(-33.33m, AnalyticalMoney.Percent(-1m, 3m));
        Assert.Equal(0m, AnalyticalMoney.Percent(5m, 0m));
    }

    [Fact]
    public void RunPeriod_SpansTheMonth_AndWarningsRoundTrip()
    {
        Assert.Equal((new DateOnly(2028, 2, 1), new DateOnly(2028, 2, 29)), RunPeriod.Bounds("2028-02"));
        Assert.Equal((new DateOnly(2027, 12, 1), new DateOnly(2027, 12, 31)), RunPeriod.Bounds("2027-12"));
        Assert.Throws<ArgumentNullException>(() => RunPeriod.Bounds(null!));
        var center = Guid.NewGuid();
        var json = RunJson.WriteWarnings([new RunWarning("EMPTY_POOL", 2, center, "none")]);
        Assert.Contains("\"step_order\":2", json, StringComparison.Ordinal);
        Assert.Equal([new RunWarning("EMPTY_POOL", 2, center, "none")], RunJson.ReadWarnings(json));
        Assert.Empty(RunJson.ReadWarnings(null));
        Assert.Empty(RunJson.ReadWarnings(" "));
        Assert.Empty(RunJson.ReadWarnings("null"));
    }

    [Fact]
    public void ScheduleJson_ReadsTheStoredWeightsAndFilter()
    {
        var center = Guid.NewGuid();
        var weights = ScheduleJson.ReadWeights($$"""{"{{center}}": 60.5, "not-a-center": 3, "{{Guid.NewGuid()}}": "x"}""");
        Assert.Equal([new StepDownWeight(center, 60.5m)], weights);
        Assert.Empty(ScheduleJson.ReadWeights(null));
        Assert.Empty(ScheduleJson.ReadWeights("[1]"));

        var filter = ScheduleJson.ReadFilter($$"""{"center_ids": ["{{center}}", "bad", 5], "categories": ["PRODUCTION"]}""");
        Assert.Equal([center, Guid.Empty], filter!.CenterIds);
        Assert.Equal(["PRODUCTION"], filter.Categories);
        var open = ScheduleJson.ReadFilter(/*lang=json,strict*/ """{"center_ids": "x"}""");
        Assert.Null(open!.CenterIds);
        Assert.Null(open.Categories);
        Assert.Null(ScheduleJson.ReadFilter(null));
        Assert.Null(ScheduleJson.ReadFilter("[]"));
    }

    [Fact]
    public void ScheduleRules_CheckTheFormAndBuildTheSteps()
    {
        var failures = new List<ValidationFailure>();
        ScheduleRules.Check(failures, new CreateScheduleCommand());
        Assert.Equal(["name", "steps"], failures.Select(f => f.PropertyName));

        failures.Clear();
        ScheduleRules.Check(failures, new CreateScheduleCommand { Name = Text(new string('n', 161)), Description = Text(new string('d', 2001)), Steps = new Optional<IReadOnlyList<ScheduleStepInput>?>([]) });
        Assert.Equal(["name", "description", "steps"], failures.Select(f => f.PropertyName));

        var center = Guid.NewGuid();
        var other = Guid.NewGuid();
        using var weights = JsonDocument.Parse($$"""{"{{center}}": 50, "{{other}}": 50.00009, "x": "y", "{{Guid.NewGuid()}}": 101}""");
        failures.Clear();
        ScheduleRules.Check(failures, new CreateScheduleCommand { Name = Text("n"), Steps = new Optional<IReadOnlyList<ScheduleStepInput>?>([new ScheduleStepInput(1, center, "FIXED_PERCENTAGE", null, null, weights.RootElement.Clone(), null)]) });
        Assert.Equal(["steps.0.fixed_weights_json.x", "steps.0.fixed_weights_json.{Guid}", "steps.0.fixed_weights_json", "steps.0.fixed_weights_json"], failures.Select(f => Normalize(f.PropertyName)));

        var schedule = new ApportionmentSchedule { Description = "kept" };
        ScheduleRules.Apply(schedule, new UpdateScheduleCommand { Name = Text("Renamed"), IsActive = new Optional<bool?>(false) });
        Assert.Equal(("Renamed", "kept", false), (schedule.Name, schedule.Description, schedule.IsActive));
        ScheduleRules.Apply(schedule, new UpdateScheduleCommand { Name = Text("Again"), Description = new Optional<string?>(value: null) });
        Assert.Equal(("Again", null, true), (schedule.Name, schedule.Description, schedule.IsActive));

        using var filter = JsonDocument.Parse("""{"categories":["X"]}""");
        var built = ScheduleRules.BuildSteps(schedule, new UpdateScheduleCommand { Steps = new Optional<IReadOnlyList<ScheduleStepInput>?>([new ScheduleStepInput(2, center, "CUSTOM", null, null, null, filter.RootElement.Clone())]) });
        Assert.Equal((schedule.Id, 2, center, "CUSTOM", false, null, /*lang=json,strict*/ """{"categories":["X"]}"""), (built[0].ApportionmentScheduleId, built[0].StepOrder, built[0].SourceCenterId, built[0].DriverType, built[0].IncludeDescendants, built[0].FixedWeightsJson, built[0].TargetFilterJson));
        Assert.Throws<ArgumentNullException>(() => ScheduleRules.Check(failures, null!));
        Assert.Throws<ArgumentNullException>(() => ScheduleRules.Apply(null!, new CreateScheduleCommand()));
        Assert.Throws<ArgumentNullException>(() => ScheduleRules.BuildSteps(null!, new CreateScheduleCommand()));
    }

    [Fact]
    public async Task ScheduleRules_RefuseANameTakenAndCentersAndDriversThatDoNotExist()
    {
        var schedules = new Mock<IRepository<ApportionmentSchedule>>();
        var drivers = new Mock<IRepository<AllocationDriver>>();
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        _ = schedules.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<ApportionmentSchedule, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = drivers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AllocationDriver, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _ = centers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var lookups = new ScheduleLookups(schedules.Object, drivers.Object);
        var step = new ScheduleStepInput(1, Guid.NewGuid(), "CUSTOM", Guid.NewGuid(), null, null, null);
        var failures = new List<ValidationFailure>();

        await ScheduleRules.CheckLookupsAsync(failures, new CreateScheduleCommand { Name = Text("Taken"), Steps = new Optional<IReadOnlyList<ScheduleStepInput>?>([step, new ScheduleStepInput(null, null, null, null, null, null, null)]) }, null, lookups, new CenterLookups(centers.Object, new StubProjectLookup()), CancellationToken.None);
        await ScheduleRules.CheckLookupsAsync(failures, new CreateScheduleCommand(), null, lookups, new CenterLookups(centers.Object, new StubProjectLookup()), CancellationToken.None);

        Assert.Equal(["name", "steps.0.source_center_id", "steps.0.allocation_driver_id"], failures.Select(f => f.PropertyName));
        Assert.True(await lookups.ScheduleExistsAsync(Guid.NewGuid(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ScheduleRules.CheckLookupsAsync(failures, null!, null, lookups, new CenterLookups(centers.Object, new StubProjectLookup()), CancellationToken.None));
    }

    [Fact]
    public async Task ReportRules_CheckTheFiltersAndReadThem()
    {
        var failures = new List<ValidationFailure>();
        ReportFilterRules.Check(failures, new ReportFilter());
        Assert.Empty(failures);

        ReportFilterRules.Check(failures, new ReportFilter("2027-02-30", "x", "a", "b", "c", "d", "e", "maybe", "team", "xml"));
        Assert.Equal(["from", "to", "cost_center_id", "profit_center_id", "center_id", "project_id", "product_line_id", "include_descendants", "group_by", "format"], failures.Select(f => f.PropertyName));

        failures.Clear();
        ReportFilterRules.Check(failures, new ReportFilter("2027-03-02", "2027-03-01", IncludeDescendants: "TRUE"));
        Assert.Equal(["to"], failures.Select(f => f.PropertyName));

        var centers = new Mock<IRepository<AnalyticalCenter>>();
        _ = centers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        failures.Clear();
        await ReportFilterRules.CheckLookupsAsync(failures, new ReportFilter(CostCenterId: Guid.NewGuid().ToString(), ProfitCenterId: "bad", CenterId: Guid.NewGuid().ToString()), new CenterLookups(centers.Object, new StubProjectLookup()), CancellationToken.None);
        Assert.Equal(["cost_center_id", "center_id"], failures.Select(f => f.PropertyName));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ReportFilterRules.CheckLookupsAsync(failures, null!, new CenterLookups(centers.Object, new StubProjectLookup()), CancellationToken.None));

        var id = Guid.NewGuid();
        var scope = ReportScope.Of(new ReportFilter("2027-03-01", "bad", id.ToString(), "bad", IncludeDescendants: "True", GroupBy: "project"));
        Assert.Equal((new DateOnly(2027, 3, 1), null, id, null, true, "project"), (scope.From, scope.To, scope.CostCenterId, scope.ProfitCenterId, scope.IncludeDescendants, scope.GroupBy));
        Assert.True(ReportScope.Of(new ReportFilter(IncludeDescendants: "1")).IncludeDescendants);
        Assert.False(ReportScope.Of(new ReportFilter(IncludeDescendants: "0")).IncludeDescendants);
        Assert.False(ReportScope.Of(new ReportFilter()).IncludeDescendants);
    }

    [Fact]
    public void MarginMath_AndCsv_FollowTheIncomeStatement()
    {
        static LedgerRow Row(string element, decimal amount, string type = "MANUAL_ADJUSTMENT") =>
            new(null, null, null, null, element, type, amount, new DateOnly(2027, 1, 1));
        var statement = MarginMath.Statement([Row("REVENUE", 1000m), Row("VARIABLE_DIRECT", 250m), Row("FIXED_DIRECT", 150m), Row("INDIRECT_AUXILIARY", 100m), Row("INDIRECT_AUXILIARY", 60m, "STEP_DOWN_APPORTIONMENT"), Row("NON_OPERATING", 7m)]);

        Assert.Equal((750m, 75m, 600m, 60m, 440m, 44m, 7m), (statement.ContributionMargin1, statement.ContributionMargin1Pct, statement.ContributionMargin2, statement.ContributionMargin2Pct, statement.OperatingResult, statement.OperatingResultPct, statement.NonOperating));
        Assert.Equal(0m, MarginMath.Statement([]).OperatingResultPct);

        var csv = ReportCsv.ContributionMargin(new ContributionMarginReportDto { Statement = statement });
        Assert.StartsWith("line,amount,margin_pct\noperating_revenues,1000.00,100.00\ndirect_variable_costs,250.00,\ncontribution_margin_1,750.00,75.00\n", csv, StringComparison.Ordinal);
        var comparison = ReportCsv.DirectVsApportioned(new DirectVsApportionedReportDto { Rows = [new ComparisonRowDto { Code = "A", Name = "North, \"main\"", DirectCost = 1.5m }] });
        Assert.EndsWith("A,\"North, \"\"main\"\"\",1.50,0.00,0.00,0.00,0.00,0.00\n", comparison, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => ReportCsv.ContributionMargin(null!));
        Assert.Throws<ArgumentNullException>(() => ReportCsv.DirectVsApportioned(null!));
        Assert.Throws<ArgumentNullException>(() => MarginMath.Statement(null!));
    }

    [Fact]
    public void Poster_BuildsOneEntryPerAllocation_OnTheDimensionOfEveryCenter()
    {
        var cost = new AnalyticalCenter { Code = "C" };
        var profit = new AnalyticalCenter { Code = "P", CenterType = "PROFIT_CENTER" };
        var run = new ApportionmentRun { PeriodKey = "2027-02", PeriodEnd = new DateOnly(2027, 2, 28) };
        var allocation = new ApportionmentRunAllocation { StepOrder = 3, SourceCenterId = cost.Id, TargetCenterId = profit.Id, AllocatedAmount = 12.34m };

        var posted = RunPoster.Build(run, [allocation], new Dictionary<Guid, AnalyticalCenter> { [cost.Id] = cost, [profit.Id] = profit });

        var entry = Assert.Single(posted);
        Assert.Equal((entry.Entry.Id, "STEP_DOWN_APPORTIONMENT", "Step-down apportionment 2027-02 step 3", new DateOnly(2027, 2, 28)), (allocation.AnalyticalEntryId!.Value, entry.Entry.EntryType, entry.Entry.Description, entry.Entry.PostingDate));
        Assert.Equal([-12.34m, 12.34m], entry.Lines.Select(l => l.Amount));
        Assert.Equal(new Guid?[] { cost.Id, null }, entry.Lines.Select(l => l.CostCenterId));
        Assert.Equal(new Guid?[] { null, profit.Id }, entry.Lines.Select(l => l.ProfitCenterId));
        Assert.All(entry.Lines, l => Assert.Equal(("APPORTIONMENT", allocation.Id), (l.DerivationSource, l.ApportionmentStepId)));
    }

    [Fact]
    public async Task UsageSources_AndConsolidatedPeriods_AskTheRepositories()
    {
        var steps = new Mock<IRepository<ApportionmentScheduleStep>>();
        var allocations = new Mock<IRepository<ApportionmentRunAllocation>>();
        var runs = new Mock<IRepository<ApportionmentRun>>();
        _ = steps.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<ApportionmentScheduleStep, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = allocations.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<ApportionmentRunAllocation, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _ = runs.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<ApportionmentRun, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        Assert.True(await new ScheduleStepCenterUsage(steps.Object).IsUsedAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.False(await new RunAllocationCenterUsage(allocations.Object).IsUsedAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.True(await new ConsolidatedRunPeriods(runs.Object).IsConsolidatedAsync("2027-01", CancellationToken.None));
    }

    [Fact]
    public async Task Handlers_RefuseANullRequest()
    {
        var schedules = new Mock<IRepository<ApportionmentSchedule>>().Object;
        var scheduleSteps = new Mock<IRepository<ApportionmentScheduleStep>>().Object;
        var runs = new Mock<IRepository<ApportionmentRun>>().Object;
        var runSteps = new Mock<IRepository<ApportionmentRunStep>>().Object;
        var allocations = new Mock<IRepository<ApportionmentRunAllocation>>().Object;
        var unitOfWork = Mock.Of<IUnitOfWork>();
        var token = CancellationToken.None;
        var trace = new RunTrace(runSteps, allocations);

        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreateScheduleCommandHandler(schedules, scheduleSteps, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateScheduleCommandHandler(schedules, scheduleSteps, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteScheduleCommandHandler(schedules, scheduleSteps, unitOfWork).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetScheduleQueryHandler(schedules, scheduleSteps, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetRunQueryHandler(runs, trace, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => trace.LoadAsync(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new RunSnapshotWriter(runs, runSteps, allocations).StoreAsync(Guid.NewGuid(), "2027-01", "PREVIEW", null!, null, token));
        Assert.Throws<ArgumentNullException>(() => RunDtoFactory.Create(Mapper, null!));
        Assert.Throws<ArgumentNullException>(() => ScheduleDtoFactory.Create(Mapper, null!, []));
        Assert.Throws<ArgumentNullException>(() => new RunFilter().Apply(null!));
    }

    [Fact]
    public async Task Handlers_RefuseMissingRows()
    {
        var schedules = new Mock<IRepository<ApportionmentSchedule>>();
        var scheduleSteps = new Mock<IRepository<ApportionmentScheduleStep>>().Object;
        var runs = new Mock<IRepository<ApportionmentRun>>();
        var token = CancellationToken.None;

        await Assert.ThrowsAsync<EntityNotFoundException>(() => new UpdateScheduleCommandHandler(schedules.Object, scheduleSteps, Mock.Of<IUnitOfWork>(), Mapper).Handle(new UpdateScheduleCommand { Id = Guid.NewGuid() }, token));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new DeleteScheduleCommandHandler(schedules.Object, scheduleSteps, Mock.Of<IUnitOfWork>()).Handle(new DeleteScheduleCommand(Guid.NewGuid()), token));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetScheduleQueryHandler(schedules.Object, scheduleSteps, Mapper).Handle(new GetScheduleQuery(Guid.NewGuid()), token));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetRunQueryHandler(runs.Object, new RunTrace(Mock.Of<IRepository<ApportionmentRunStep>>(), Mock.Of<IRepository<ApportionmentRunAllocation>>()), Mapper).Handle(new GetRunQuery(Guid.NewGuid()), token));
    }

    private static Optional<string?> Text(string value) => new(value);

    private static string Normalize(string field) =>
        string.Join('.', field.Split('.').Select(part => Guid.TryParse(part, out _) ? "{Guid}" : part));

    private static string Code(Action action) => Assert.Throws<FieldRuleViolationException>(action).Code;
}
