// <copyright file="AnalyticalEntryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Derivation;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AnalyticalAccounting;

/// <summary>The analytical ledger: the derivation engine, the line builder, the reversal mirror and the handlers.</summary>
public sealed class AnalyticalEntryTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AnalyticalAccountingMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
    private static readonly DateOnly Day = new(2027, 3, 15);

    [Fact]
    public void Registration_AddsTheUsageSourceAndTheServicesOfTheLedger()
    {
        var services = new ServiceCollection();

        _ = services.AddAnalyticalAccounting();
        _ = services.AddAnalyticalAccounting();

        Assert.Contains(services, d => d.ServiceType == typeof(ConsolidatedPeriods));
        Assert.Single(services, d => d.ServiceType == typeof(ICenterUsageSource) && d.ImplementationType == typeof(EntryLineCenterUsage));
    }

    [Fact]
    public async Task CenterUsage_IsReported_WhenALineIsBookedOnTheCenter()
    {
        var lines = new Mock<IRepository<AnalyticalEntryLine>>();
        _ = lines.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalEntryLine, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var source = new EntryLineCenterUsage(lines.Object);

        Assert.True(await source.IsUsedAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.True(await new CenterUsage([source]).IsUsedAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task ConsolidatedPeriods_AreReported_WhenAnySourceSaysSo()
    {
        Assert.False(await new ConsolidatedPeriods([]).IsConsolidatedAsync("2027-03", CancellationToken.None));
        Assert.False(await new ConsolidatedPeriods([new Period(consolidated: false)]).IsConsolidatedAsync("2027-03", CancellationToken.None));
        Assert.True(await new ConsolidatedPeriods([new Period(consolidated: false), new Period(consolidated: true)]).IsConsolidatedAsync("2027-03", CancellationToken.None));
    }

    [Fact]
    public void Money_RoundsHalfAwayFromZeroAndCutsRatios()
    {
        Assert.Equal(1001L, AnalyticalMoney.ToCents(10.005m));
        Assert.Equal(-1001L, AnalyticalMoney.ToCents(-10.005m));
        Assert.Equal(10.01m, AnalyticalMoney.FromCents(1001));
        Assert.Equal(33.3333m, AnalyticalMoney.Truncate4(33.33339999m));
        Assert.Equal(1.2346m, AnalyticalMoney.Round4(1.23456m));
    }

    [Fact]
    public void Engine_PrefersChosenDimensions_ThenRules_ThenCenterDefaults()
    {
        var cost = Guid.NewGuid();
        var profit = Guid.NewGuid();
        var fallbackProfit = Guid.NewGuid();
        var project = Guid.NewGuid();
        var account = Guid.NewGuid();
        var rules = new[]
        {
            new AnalyticalDerivationRule { Priority = 10, AccountId = account, CostCenterId = cost, CostElementType = "FIXED_DIRECT" },
            new AnalyticalDerivationRule { Priority = 20, AccountId = account, ProfitCenterId = profit, ProjectId = project },
        };
        var defaults = new Dictionary<Guid, CenterDefaults> { [cost] = new(fallbackProfit, Guid.NewGuid(), Guid.NewGuid(), "NON_OPERATING") };

        var ruled = DerivationEngine.Resolve(rules, new DerivationContext(Day, AccountId: account), new DerivationDimensions(), defaults);
        var chosen = DerivationEngine.Resolve(rules, new DerivationContext(Day, AccountId: account), new DerivationDimensions(ProjectId: Guid.Empty, CostElementType: "REVENUE"), defaults);
        var onlyDefaults = DerivationEngine.Resolve([], new DerivationContext(Day), new DerivationDimensions(CostCenterId: cost), defaults);
        var unknownCenter = DerivationEngine.Resolve([], new DerivationContext(Day), new DerivationDimensions(CostCenterId: Guid.NewGuid()), defaults);
        var blank = DerivationEngine.Resolve([], new DerivationContext(Day), new DerivationDimensions(CostElementType: string.Empty), defaults);

        Assert.Equal((cost, profit, project, "FIXED_DIRECT"), (ruled.Dimensions.CostCenterId, ruled.Dimensions.ProfitCenterId, ruled.Dimensions.ProjectId, ruled.Dimensions.CostElementType));
        Assert.Equal(DerivationEngine.Rule, ruled.Source);
        Assert.Equal(2, ruled.RuleIds.Count);
        Assert.Equal((Guid.Empty, "REVENUE", DerivationEngine.Manual), (chosen.Dimensions.ProjectId, chosen.Dimensions.CostElementType, chosen.Source));
        Assert.Equal(cost, chosen.Dimensions.CostCenterId);
        Assert.Equal((fallbackProfit, "NON_OPERATING", DerivationEngine.Manual), (onlyDefaults.Dimensions.ProfitCenterId, onlyDefaults.Dimensions.CostElementType, onlyDefaults.Source));
        Assert.Equal(DerivationEngine.MasterDefault, onlyDefaults.Provenance["profit_center_id"]);
        Assert.Null(unknownCenter.Dimensions.ProfitCenterId);
        Assert.Null(blank.Dimensions.CostElementType);
        Assert.Equal(DerivationEngine.Manual, blank.Source);
        Assert.Equal("cost_element_type", DerivationEngine.NameOf(4));
    }

    [Fact]
    public void Engine_OrdersRulesByPriorityThenSpecificityThenId_AndSkipsTheOnesThatDoNotApply()
    {
        var account = Guid.NewGuid();
        var counterparty = Guid.NewGuid();
        var cause = Guid.NewGuid();
        var product = Guid.NewGuid();
        var category = Guid.NewGuid();
        var low = new AnalyticalDerivationRule { Priority = 5, AccountId = account, ProjectId = Guid.NewGuid() };
        var specific = new AnalyticalDerivationRule { Priority = 9, AccountId = account, CounterpartyType = "supplier", CounterpartyId = counterparty, ProjectId = Guid.NewGuid() };
        var broad = new AnalyticalDerivationRule { Priority = 9, AccountId = account, ProjectId = Guid.NewGuid() };
        var twinA = new AnalyticalDerivationRule { Priority = 30, JournalType = "GL", ProjectId = Guid.NewGuid() };
        var twinB = new AnalyticalDerivationRule { Priority = 30, JournalType = "GL", ProjectId = Guid.NewGuid() };
        var rules = new[]
        {
            broad,
            twinB,
            new AnalyticalDerivationRule { Priority = 1, AccountId = account, ProjectId = Guid.NewGuid(), IsActive = false },
            new AnalyticalDerivationRule { Priority = 1, AccountId = account, ProjectId = Guid.NewGuid(), ValidFrom = new DateOnly(2027, 3, 16) },
            new AnalyticalDerivationRule { Priority = 1, AccountId = account, ProjectId = Guid.NewGuid(), ValidTo = new DateOnly(2027, 3, 14) },
            new AnalyticalDerivationRule { Priority = 1, AccountId = Guid.NewGuid(), ProjectId = Guid.NewGuid() },
            new AnalyticalDerivationRule { Priority = 1, AccountId = account, JournalType = "SALES", ProjectId = Guid.NewGuid() },
            new AnalyticalDerivationRule { Priority = 1, AccountingCauseId = Guid.NewGuid(), ProjectId = Guid.NewGuid() },
            new AnalyticalDerivationRule { Priority = 1, ProductId = Guid.NewGuid(), ProjectId = Guid.NewGuid() },
            new AnalyticalDerivationRule { Priority = 1, ProductCategoryId = Guid.NewGuid(), ProjectId = Guid.NewGuid() },
            new AnalyticalDerivationRule { Priority = 1, AccountId = account, CounterpartyType = "customer", ProjectId = Guid.NewGuid() },
            new AnalyticalDerivationRule { Priority = 1, AccountId = account, CounterpartyId = Guid.NewGuid(), ProjectId = Guid.NewGuid() },
            specific,
            twinA,
            low,
        };
        var context = new DerivationContext(Day, cause, "GL", product, category, account, "supplier", counterparty);

        var matching = DerivationEngine.Matching(rules, context);
        var twins = new[] { twinA, twinB }.OrderBy(r => r.Id.ToString(), StringComparer.Ordinal).ToList();

        Assert.Equal([low.Id, specific.Id, broad.Id, twins[0].Id, twins[1].Id], matching.Select(r => r.Id));
    }

    [Fact]
    public void Engine_RefusesNullArguments()
    {
        var context = new DerivationContext(Day);

        Assert.Throws<ArgumentNullException>(() => DerivationEngine.Resolve(null!, context, new DerivationDimensions(), new Dictionary<Guid, CenterDefaults>()));
        Assert.Throws<ArgumentNullException>(() => DerivationEngine.Resolve([], null!, new DerivationDimensions(), new Dictionary<Guid, CenterDefaults>()));
        Assert.Throws<ArgumentNullException>(() => DerivationEngine.Resolve([], context, null!, new Dictionary<Guid, CenterDefaults>()));
        Assert.Throws<ArgumentNullException>(() => DerivationEngine.Resolve([], context, new DerivationDimensions(), null!));
        Assert.Throws<ArgumentNullException>(() => DerivationEngine.Matching(null!, context));
        Assert.Throws<ArgumentNullException>(() => DerivationEngine.Matching([], null!));
        Assert.True(DerivationEngine.IsWithin(null, null, Day));
        Assert.False(DerivationEngine.IsWithin(Day.AddDays(1), null, Day));
        Assert.False(DerivationEngine.IsWithin(null, Day.AddDays(-1), Day));
        Assert.True(DerivationEngine.IsWithin(Day, Day, Day));
    }

    [Fact]
    public void Builder_SplitsByPercentageAndAmount_AndLetsVectorsOverrideTheLine()
    {
        var a = Center("A");
        var b = Center("B");
        var entry = Entry();
        var byPercentage = Line(100m) with { Description = "split", Vectors = [Percentage(a.Id, 33.3333m), Percentage(b.Id, 66.6667m)] };
        var byAmount = Line(-10m) with
        {
            CostCenterId = a.Id,
            Vectors = [new EntryVectorInput(default, default, default, default, new Optional<string?>("REVENUE"), null, -4m), new EntryVectorInput(new Optional<Guid?>(b.Id), default, default, default, default, null, -6m)],
        };

        var lines = EntryLineBuilder.Build(entry, [byPercentage, byAmount], [], Centers(a, b));

        Assert.Equal([33.33m, 66.67m, -4m, -6m], lines.Select(l => l.Amount));
        Assert.Equal([1, 2, 3, 4], lines.Select(l => l.LineNumber));
        Assert.Equal([33.3333m, 66.6667m, 40m, 60m], lines.Select(l => l.SplitPercentage!.Value));
        Assert.Equal(["FIXED_DIRECT", "FIXED_DIRECT", "REVENUE", "FIXED_DIRECT"], lines.Select(l => l.CostElementType));
        Assert.Equal([a.Id, b.Id, a.Id, b.Id], lines.Select(l => l.CostCenterId!.Value));
        Assert.All(lines, l => Assert.Equal((entry.Id, entry.PeriodKey, entry.PostingDate), (l.AnalyticalEntryId, l.PeriodKey, l.PostingDate)));
        Assert.Equal("split", lines[0].Description);
    }

    [Fact]
    public void Builder_HandlesAZeroTotalOfVectorsByAmount_AndAMissingAmount()
    {
        var a = Center("A");
        var zero = Line(0m) with { CostCenterId = a.Id, Vectors = [new EntryVectorInput(default, default, default, default, default, null, 0m)] };
        var missing = Line(null) with { CostCenterId = a.Id };

        var lines = EntryLineBuilder.Build(Entry(), [zero, missing], [], Centers(a));

        Assert.Equal([0m, 0m], lines.Select(l => l.Amount));
        Assert.Equal(0m, lines[0].SplitPercentage);
        Assert.Null(lines[1].SplitPercentage);
        Assert.Contains("\"provenance\"", lines[0].DerivationMetaJson, StringComparison.Ordinal);
    }

    [Fact]
    public void Builder_RefusesLinesThatBreakTheRules()
    {
        var a = Center("A");
        var inactive = Center("OFF");
        inactive.IsActive = false;
        var early = Center("EARLY");
        early.ValidFrom = Day.AddDays(1);
        var late = Center("LATE");
        late.ValidTo = Day.AddDays(-1);
        var centers = Centers(a, inactive, early, late);

        Assert.Equal("analytical_line_target_required", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m)], [], centers)));
        Assert.Equal("analytical_line_cost_element_required", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { CostElementType = null, CostCenterId = a.Id }], [], centers)));
        Assert.Equal("analytical_line_cost_element_required", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { CostElementType = "OTHER", CostCenterId = a.Id }], [], centers)));
        Assert.Equal("analytical_posting_center_missing", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { CostCenterId = Guid.NewGuid() }], [], centers)));
        Assert.Equal("analytical_posting_center_missing", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { ProfitCenterId = Guid.NewGuid() }], [], centers)));
        Assert.Equal("analytical_posting_center_inactive", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { CostCenterId = inactive.Id }], [], centers)));
        Assert.Equal("analytical_posting_center_inactive", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { CostCenterId = early.Id }], [], centers)));
        Assert.Equal("analytical_posting_center_inactive", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { ProfitCenterId = late.Id }], [], centers)));
        Assert.Equal("analytical_vector_mixed_modes", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { Vectors = [Percentage(a.Id, 50m), Amount(a.Id, 1m)] }], [], centers)));
        Assert.Equal("analytical_vector_value_required", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { Vectors = [Percentage(a.Id, 50m), new EntryVectorInput(default, default, default, default, default, null, null)] }], [], centers)));
        Assert.Equal("analytical_vector_amount_sum", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { Vectors = [Amount(a.Id, 0.5m)] }], [], centers)));
        Assert.Equal("analytical_vector_percentage_sum", Code(() => EntryLineBuilder.Build(Entry(), [Line(1m) with { Vectors = [Percentage(a.Id, 99m)] }], [], centers)));
        Assert.Throws<ArgumentNullException>(() => EntryLineBuilder.Build(null!, [], [], centers));
        Assert.Throws<ArgumentNullException>(() => EntryLineBuilder.Build(Entry(), null!, [], centers));
        Assert.Throws<ArgumentNullException>(() => EntryLineBuilder.Build(Entry(), [], null!, centers));
        Assert.Throws<ArgumentNullException>(() => EntryLineBuilder.Build(Entry(), [], [], null!));
    }

    [Fact]
    public void Mirror_NegatesTheLinesAndFlagsTheOriginal()
    {
        var entry = new AnalyticalEntry { EntryType = "MANUAL_ADJUSTMENT", PostingDate = Day, PeriodKey = "2027-03", Currency = "CHF", SourceType = "manual", SourceId = Guid.NewGuid(), GlJournalEntryId = Guid.NewGuid(), InvoiceId = Guid.NewGuid(), ApportionmentRunId = Guid.NewGuid() };
        var second = new AnalyticalEntryLine { AnalyticalEntryId = entry.Id, LineNumber = 2, Amount = -5m, CostElementType = "REVENUE", DerivationSource = "RULE", ApportionmentStepId = Guid.NewGuid(), Description = "two" };
        var first = new AnalyticalEntryLine { AnalyticalEntryId = entry.Id, LineNumber = 1, Amount = 12.5m, CostElementType = "FIXED_DIRECT", DerivationSource = "MANUAL", SplitPercentage = 50m };

        var (reversal, lines) = EntryMirror.Reverse(entry, [second, first], reason: null);
        var (named, _) = EntryMirror.Reverse(new AnalyticalEntry(), [], "Because");

        Assert.Equal(("REVERSAL", "Reversal of " + entry.Id, "CHF", entry.ApportionmentRunId, entry.InvoiceId), (reversal.EntryType, reversal.Description, reversal.Currency, reversal.ApportionmentRunId, reversal.InvoiceId));
        Assert.Equal([1, 2], lines.Select(l => l.LineNumber));
        Assert.Equal([-12.5m, 5m], lines.Select(l => l.Amount));
        Assert.All(lines, l => Assert.Equal(reversal.Id, l.AnalyticalEntryId));
        Assert.Null(lines[0].SplitPercentage);
        Assert.Equal(second.ApportionmentStepId, lines[1].ApportionmentStepId);
        Assert.True(entry.IsReversed);
        Assert.Equal(reversal.Id, entry.ReversedByEntryId);
        Assert.Equal("Because", named.Description);
        Assert.Throws<ArgumentNullException>(() => EntryMirror.Reverse(null!, [], null));
        Assert.Throws<ArgumentNullException>(() => EntryMirror.Reverse(new AnalyticalEntry(), null!, null));
    }

    [Fact]
    public void Rules_CheckTheFormOfAnAdjustment()
    {
        var failures = new List<ValidationFailure>();
        EntryRules.Check(failures, new PostEntryCommand());
        Assert.Equal(["posting_date", "lines"], failures.Select(f => f.PropertyName));

        failures.Clear();
        EntryRules.Check(failures, new PostEntryCommand { PostingDate = new Optional<DateOnly?>(Day), Lines = new Optional<IReadOnlyList<EntryLineInput>?>(value: null) });
        Assert.Equal(["lines"], failures.Select(f => f.PropertyName));

        failures.Clear();
        EntryRules.Check(failures, new PostEntryCommand { PostingDate = new Optional<DateOnly?>(Day), Lines = new Optional<IReadOnlyList<EntryLineInput>?>([]) });
        Assert.Equal(["lines"], failures.Select(f => f.PropertyName));

        failures.Clear();
        var bad = Line(null) with { CostElementType = "X", Vectors = [] };
        var vectors = Line(1m) with { Vectors = [new EntryVectorInput(default, default, default, default, new Optional<string?>("X"), 0m, null), Percentage(Guid.NewGuid(), 100m)] };
        EntryRules.Check(failures, new PostEntryCommand { PostingDate = new Optional<DateOnly?>(Day), Lines = new Optional<IReadOnlyList<EntryLineInput>?>([bad, vectors]) });
        Assert.Equal(["lines.0.amount", "lines.0.cost_element_type", "lines.0.vectors", "lines.1.vectors.0.cost_element_type", "lines.1.vectors.0.percentage"], failures.Select(f => f.PropertyName));

        Assert.Throws<ArgumentNullException>(() => EntryRules.Check(failures, null!));
        Assert.Throws<ArgumentNullException>(() => EntryRules.Check(null!, new PostEntryCommand()));
    }

    [Fact]
    public async Task Rules_CheckTheCentersOfTheLines_AndAskOncePerCenter()
    {
        var known = Guid.NewGuid();
        var unknown = Guid.NewGuid();
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        _ = centers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var lookups = new CenterLookups(centers.Object, new StubProjectLookup());
        var body = new PostEntryCommand
        {
            Lines = new Optional<IReadOnlyList<EntryLineInput>?>([Line(1m) with { CostCenterId = unknown, ProfitCenterId = unknown, Vectors = [new EntryVectorInput(new Optional<Guid?>(unknown), new Optional<Guid?>(known), default, default, default, null, 1m)] }]),
        };
        var failures = new List<ValidationFailure>();

        await EntryRules.CheckLookupsAsync(failures, body, lookups, CancellationToken.None);
        await EntryRules.CheckLookupsAsync(failures, new PostEntryCommand(), lookups, CancellationToken.None);

        Assert.Equal(["lines.0.cost_center_id", "lines.0.profit_center_id", "lines.0.vectors.0.cost_center_id", "lines.0.vectors.0.profit_center_id"], failures.Select(f => f.PropertyName));
        centers.Verify(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryRules.CheckLookupsAsync(null!, body, lookups, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryRules.CheckLookupsAsync(failures, null!, lookups, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryRules.CheckLookupsAsync(failures, body, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Post_IsRefused_WhenThePeriodIsConsolidated_AndPostsOtherwise()
    {
        var center = Center("A");
        var entries = new Mock<IRepository<AnalyticalEntry>>();
        var lines = new Mock<IRepository<AnalyticalEntryLine>>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var command = new PostEntryCommand
        {
            PostingDate = new Optional<DateOnly?>(Day),
            Description = new Optional<string?>("Adjust"),
            Lines = new Optional<IReadOnlyList<EntryLineInput>?>([Line(10m) with { CostCenterId = center.Id }, Line(-10m) with { CostCenterId = center.Id }]),
        };

        var locked = Handler(entries, lines, unitOfWork, center, consolidated: true);
        var open = Handler(entries, lines, unitOfWork, center, consolidated: false);

        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => locked.Handle(command, CancellationToken.None));
        var posted = await open.Handle(command, CancellationToken.None);

        Assert.Equal("analytical_period_consolidated", error.Code);
        Assert.Equal(("MANUAL_ADJUSTMENT", "EUR", "2027-03", 2), (posted.EntryType, posted.Currency, posted.PeriodKey, posted.Lines.Count));
        entries.Verify(r => r.AddAsync(It.Is<AnalyticalEntry>(e => e.SourceType == "manual"), It.IsAny<CancellationToken>()), Times.Once);
        lines.Verify(r => r.AddAsync(It.IsAny<AnalyticalEntryLine>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => open.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Reverse_IsRefused_ForApportionmentEntriesAndMissingOnes()
    {
        var apportioned = new AnalyticalEntry { EntryType = "STEP_DOWN_APPORTIONMENT" };
        var reversed = new AnalyticalEntry { EntryType = "MANUAL_ADJUSTMENT", IsReversed = true };
        var entries = new Mock<IRepository<AnalyticalEntry>>();
        _ = entries.Setup(r => r.GetByIdAsync(apportioned.Id, It.IsAny<CancellationToken>())).ReturnsAsync(apportioned);
        _ = entries.Setup(r => r.GetByIdAsync(reversed.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reversed);
        var handler = new ReverseEntryCommandHandler(entries.Object, Mock.Of<IRepository<AnalyticalEntryLine>>(), Mock.Of<IUnitOfWork>(), Mapper);

        var step = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new ReverseEntryCommand { Id = apportioned.Id }, CancellationToken.None));
        var twice = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new ReverseEntryCommand { Id = reversed.Id }, CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ReverseEntryCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.Equal("analytical_entry_apportionment", step.Code);
        Assert.Equal("analytical_entry_already_reversed", twice.Code);
    }

    [Fact]
    public async Task Handlers_RefuseANullRequest()
    {
        var entries = Mock.Of<IRepository<AnalyticalEntry>>();
        var lines = Mock.Of<IRepository<AnalyticalEntryLine>>();
        var rules = Mock.Of<IRepository<AnalyticalDerivationRule>>();
        var centers = Mock.Of<IRepository<AnalyticalCenter>>();
        var token = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetEntryQueryHandler(entries, lines, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListEntriesQueryHandler(entries, lines, Mock.Of<IGridQuery>(), Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new TestDerivationQueryHandler(rules, centers, TimeProvider.System).Handle(null!, token));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetEntryQueryHandler(entries, lines, Mapper).Handle(new GetEntryQuery(Guid.NewGuid()), token));
        Assert.Throws<ArgumentNullException>(() => EntryDtoFactory.Create(null!, new AnalyticalEntry(), []));
        Assert.Throws<ArgumentNullException>(() => EntryDtoFactory.Create(Mapper, null!, []));
        Assert.Throws<ArgumentNullException>(() => EntryDtoFactory.Create(Mapper, new AnalyticalEntry(), null!));
        Assert.Throws<ArgumentNullException>(() => new EntryFilter().Apply(null!, Array.Empty<AnalyticalEntryLine>().AsQueryable()));
        Assert.Throws<ArgumentNullException>(() => new EntryFilter().Apply(Array.Empty<AnalyticalEntry>().AsQueryable(), null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => DerivationCenters.DefaultsAsync(null!, token));
        Assert.Throws<ArgumentNullException>(() => DerivationCenters.Defaults(null!));
    }

    [Fact]
    public void Filter_NarrowsEntriesByHeaderAndByTheDimensionsOfTheirLines()
    {
        var cost = Guid.NewGuid();
        var profit = Guid.NewGuid();
        var project = Guid.NewGuid();
        var productLine = Guid.NewGuid();
        var run = Guid.NewGuid();
        var journal = Guid.NewGuid();
        var invoice = Guid.NewGuid();
        var source = Guid.NewGuid();
        var wanted = new AnalyticalEntry { EntryType = "REVERSAL", PeriodKey = "2027-03", SourceType = "manual", SourceId = source, ApportionmentRunId = run, GlJournalEntryId = journal, InvoiceId = invoice };
        var other = new AnalyticalEntry { EntryType = "MANUAL_ADJUSTMENT", PeriodKey = "2027-04" };
        var lines = new[]
        {
            new AnalyticalEntryLine { AnalyticalEntryId = wanted.Id, CostCenterId = cost, ProfitCenterId = profit, ProjectId = project, ProductLineId = productLine },
            new AnalyticalEntryLine { AnalyticalEntryId = other.Id },
        }.AsQueryable();
        var entries = new[] { wanted, other }.AsQueryable();

        var filter = new EntryFilter("REVERSAL", "2027-03", "manual", source, run, journal, invoice, cost, profit, project, productLine);

        Assert.Equal([wanted], filter.Apply(entries, lines));
        Assert.Equal([wanted, other], new EntryFilter(" ", " ", " ").Apply(entries, lines));
        Assert.Empty(new EntryFilter(ProjectId: Guid.NewGuid()).Apply(entries, lines));
    }

    private static PostEntryCommandHandler Handler(Mock<IRepository<AnalyticalEntry>> entries, Mock<IRepository<AnalyticalEntryLine>> lines, Mock<IUnitOfWork> unitOfWork, AnalyticalCenter center, bool consolidated)
    {
        var rules = new Mock<IRepository<AnalyticalDerivationRule>>();
        _ = rules.Setup(r => r.ListAsync(It.IsAny<Expression<Func<AnalyticalDerivationRule, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        _ = centers.Setup(r => r.ListAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([center]);
        return new PostEntryCommandHandler(entries.Object, lines.Object, rules.Object, centers.Object, new ConsolidatedPeriods([new Period(consolidated)]), unitOfWork.Object, Mapper);
    }

    private static string Code(Action action) =>
        Assert.Throws<FieldRuleViolationException>(action).Code;

    private static AnalyticalCenter Center(string code) => new() { Code = code, Name = code };

    private static Dictionary<Guid, AnalyticalCenter> Centers(params AnalyticalCenter[] items) => items.ToDictionary(c => c.Id);

    private static AnalyticalEntry Entry() => new() { PostingDate = Day, PeriodKey = "2027-03" };

    private static EntryLineInput Line(decimal? amount) =>
        new(amount, "FIXED_DIRECT", null, null, null, null, null, null, null, null, null, null);

    private static EntryVectorInput Percentage(Guid center, decimal share) =>
        new(new Optional<Guid?>(center), default, default, default, default, share, null);

    private static EntryVectorInput Amount(Guid center, decimal value) =>
        new(new Optional<Guid?>(center), default, default, default, default, null, value);

    private sealed class Period(bool consolidated) : IConsolidatedPeriodSource
    {
        public Task<bool> IsConsolidatedAsync(string periodKey, CancellationToken cancellationToken) => Task.FromResult(consolidated);
    }
}
