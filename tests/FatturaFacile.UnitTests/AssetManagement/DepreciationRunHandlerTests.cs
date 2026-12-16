// <copyright file="DepreciationRunHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Application.AssetManagement.Runs;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The depreciation runs: execution, simulation, posting and the year-end batch, over in-memory repositories.</summary>
public sealed class DepreciationRunHandlerTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AssetManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    private static readonly DateTime Now = new(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Execute_ChargesTheAssets_AndPostsTheStatutoryLedger()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var locked = rig.AddAsset(number: "AST-LOCKED");
        locked.IsLocked = true;

        var run = await rig.ExecuteAsync("2026-01", "monthly", ledger: null, autoPost: true);

        Assert.Equal(("posted", 1, "100.00", "statutory"), (run.Status, run.AssetsProcessedCount, run.TotalDepreciationAmount, run.LedgerType));
        Assert.Equal((100m, 1100m), (asset.AccumulatedDepreciation, asset.CarryingAmount));
        var schedule = Assert.Single(rig.Schedules.Items);
        Assert.Equal("posted", schedule.Status);
        Assert.NotNull(schedule.JournalEntryId);
        Assert.Equal(2, rig.Harness.Journals.Lines.Items.Count);
    }

    [Fact]
    public async Task Execute_RefusesARepeatedOrOverlappingPeriod_AndAnInvalidCode()
    {
        var rig = new Rig();
        _ = rig.AddAsset();
        _ = await rig.ExecuteAsync("2026-01", "monthly", ledger: null, autoPost: false);

        var repeated = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.ExecuteAsync("2026-01", "monthly", ledger: null, autoPost: false));
        var overlapping = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.ExecuteAsync("2026-Q1", "quarterly", ledger: null, autoPost: false));
        var invalid = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rig.ExecuteAsync("2026-13", "monthly", ledger: null, autoPost: false));

        Assert.Equal("asset_management_depreciation_run_exists", repeated.Code);
        Assert.Equal("asset_management_depreciation_run_overlaps", overlapping.Code);
        Assert.Equal("asset_management_invalid_depreciation_period", invalid.Code);
    }

    [Fact]
    public async Task Simulate_ReturnsTheCharges_WithoutStoringAnything()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var handler = new SimulateDepreciationQueryHandler(rig.Engine);

        var simulation = await handler.Handle(new SimulateDepreciationQuery { PeriodCode = new Optional<string?>("2026-01") }, CancellationToken.None);
        var other = await handler.Handle(new SimulateDepreciationQuery { PeriodCode = new Optional<string?>("2026-01"), CategoryId = new Optional<Guid?>(Guid.NewGuid()) }, CancellationToken.None);

        Assert.Equal((1, "100.00"), (simulation.AssetsCount, simulation.TotalDepreciationAmount));
        Assert.Equal(asset.Id, Assert.Single(simulation.Lines).AssetId);
        Assert.Equal(0, other.AssetsCount);
        Assert.Empty(rig.Schedules.Items);
        Assert.Empty(rig.Books.Items);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task PostToLedger_BooksACalculatedRunOnce_AndOnlyTheStatutoryOne()
    {
        var rig = new Rig();
        _ = rig.AddAsset();
        var statutory = await rig.ExecuteAsync("2026-01", "monthly", ledger: null, autoPost: false);
        var tax = await rig.ExecuteAsync("2026-01", "monthly", "fiscal", autoPost: true);
        var handler = new PostDepreciationRunCommandHandler(rig.Runs, rig.Engine, rig.UnitOfWork.Object, Mapper);

        var posted = await handler.Handle(new PostDepreciationRunCommand(statutory.Id), CancellationToken.None);
        var again = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new PostDepreciationRunCommand(statutory.Id), CancellationToken.None));
        var notStatutory = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new PostDepreciationRunCommand(tax.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new PostDepreciationRunCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(("calculated", "posted"), (statutory.Status, posted.Status));
        Assert.Equal("asset_management_run_already_posted", again.Code);
        Assert.Equal("asset_management_run_not_statutory", notStatutory.Code);
        Assert.Equal("asset_management_depreciation_run_not_found", missing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task YearEndBatch_RunsBothLedgers_AndComparesTheTotals()
    {
        var rig = new Rig();
        _ = rig.AddAsset();
        var handler = new YearEndBatchCommandHandler(rig.Engine, rig.UnitOfWork.Object, Mapper);

        var batch = await handler.Handle(new YearEndBatchCommand { Year = new Optional<int?>(2026) }, CancellationToken.None);

        Assert.Equal((2026, "1200.00", "1200.00", "0.00"), (batch.Year, batch.CivilTotal, batch.FiscalTotal, batch.TemporaryDifference));
        Assert.Equal(("statutory", "tax"), (batch.StatutoryRun.LedgerType, batch.TaxRun.LedgerType));
        Assert.Single(batch.JournalEntryIds);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Show_ReturnsTheRun_OrNotFound()
    {
        var rig = new Rig();
        var run = new DepreciationRun { RunNumber = "DEPR-RUN-1", PeriodCode = "2026-01", PeriodType = "monthly", LedgerType = "statutory", Status = "calculated" };
        await rig.Runs.AddAsync(run);
        var handler = new GetDepreciationRunQueryHandler(rig.Runs, Mapper);

        var found = await handler.Handle(new GetDepreciationRunQuery(run.Id), CancellationToken.None);

        Assert.Equal("DEPR-RUN-1", found.RunNumber);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetDepreciationRunQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Validators_RefuseWrongInput()
    {
        var rig = new Rig();
        var categories = rig.Categories;

        var run = await new ExecuteDepreciationRunCommandValidator(rig.Assets, categories).ValidateAsync(new ExecuteDepreciationRunCommand
        {
            PeriodType = new Optional<string?>("weekly"),
            LedgerType = new Optional<string?>("shadow"),
            SingleAssetId = new Optional<Guid?>(Guid.NewGuid()),
            CategoryId = new Optional<Guid?>(Guid.NewGuid()),
        });
        var batch = await new YearEndBatchCommandValidator().ValidateAsync(new YearEndBatchCommand());

        Assert.Equal(
            ["category_id", "ledger_type", "period_code", "period_type", "single_asset_id"],
            run.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
        Assert.Equal("year", Assert.Single(batch.Errors).PropertyName);
    }

    private sealed class Rig
    {
        public Rig()
        {
            _ = Harness.Ledger.AddCalendarYear(2026);
            var clock = new Mock<IDateTimeProvider>();
            _ = clock.SetupGet(c => c.UtcNow).Returns(Now);
            _ = UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            Category = new AssetCategory { Code = "C", Name = "Category" };
            Categories.Items.Add(Category);
            var keeper = new AssetBookKeeper(Books, Categories, new InMemoryRepository<FiscalDepreciationRate>());
            var poster = new AssetLedgerPoster(Harness.Poster, Harness.DefaultAccounts, Categories, Harness.Ledger.Accounts, clock.Object);
            Engine = new DepreciationEngine(Assets, Runs, Schedules, keeper, poster, new Mock<ICurrentUserService>().Object, clock.Object);
        }

        public PostingHarness Harness { get; } = new();

        public AssetCategory Category { get; }

        public InMemoryRepository<ManagedAsset> Assets { get; } = new();

        public InMemoryRepository<AssetCategory> Categories { get; } = new();

        public InMemoryRepository<AssetBook> Books { get; } = new();

        public InMemoryRepository<DepreciationRun> Runs { get; } = new();

        public InMemoryRepository<DepreciationSchedule> Schedules { get; } = new();

        public Mock<IUnitOfWork> UnitOfWork { get; } = new();

        public DepreciationEngine Engine { get; }

        public ManagedAsset AddAsset(string number = "AST-2026-00001")
        {
            var asset = new ManagedAsset
            {
                AssetNumber = number,
                Name = "Lathe",
                CategoryId = Category.Id,
                Status = AssetStatuses.Capitalized,
                IsDepreciable = true,
                DepreciationMethod = "straight_line",
                ProRataConvention = "monthly",
                UsefulLifeMonths = 12,
                AcquisitionCost = 1200m,
                CapitalizedCost = 1200m,
                DepreciableBase = 1200m,
                CarryingAmount = 1200m,
                CapitalizationDate = new DateOnly(2026, 1, 1),
                InServiceDate = new DateOnly(2026, 1, 1),
                DepreciationStartDate = new DateOnly(2026, 1, 1),
            };
            Assets.Items.Add(asset);
            return asset;
        }

        public Task<DepreciationRunDto> ExecuteAsync(string code, string type, string? ledger, bool autoPost) =>
            new ExecuteDepreciationRunCommandHandler(Engine, UnitOfWork.Object, Mapper).Handle(
                new ExecuteDepreciationRunCommand
                {
                    PeriodCode = new Optional<string?>(code),
                    PeriodType = new Optional<string?>(type),
                    LedgerType = new Optional<string?>(ledger),
                    AutoPostToGl = new Optional<bool?>(autoPost),
                },
                CancellationToken.None);
    }
}
