// <copyright file="SeedDefaultLedgerMappingsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SeedDefaultLedgerMappingsCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_CreatesTheDefaultMappingsOfEveryActiveTemplate()
    {
        _ = _harness.AddAccount("10");
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create());
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create(ChartTemplateKeys.FrenchPcg, isActive: false));

        var created = await CreateHandler().Handle(new SeedDefaultLedgerMappingsCommand(), CancellationToken.None);

        Assert.Equal(1, created);
        var mapping = Assert.Single(_harness.Mappings.Added);
        Assert.Equal("22.02", mapping.TargetAccountCode);
        Assert.Equal(_harness.CompanyId, mapping.CompanyId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_IsIdempotent()
    {
        _ = _harness.AddAccount("10");
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create());
        _ = await CreateHandler().Handle(new SeedDefaultLedgerMappingsCommand(), CancellationToken.None);

        var second = await CreateHandler().Handle(new SeedDefaultLedgerMappingsCommand(), CancellationToken.None);

        Assert.Equal(0, second);
        Assert.Single(_harness.Mappings.Items);
    }

    [Fact]
    public async Task Handle_LimitsTheSeedingToTheRequestedTemplate()
    {
        _ = _harness.AddAccount("10");
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create(ChartTemplateKeys.FrenchPcg));

        var created = await CreateHandler().Handle(new SeedDefaultLedgerMappingsCommand(ChartTemplateKeys.SwissSme), CancellationToken.None);

        Assert.Equal(0, created);
        Assert.Empty(_harness.Mappings.Items);
    }

    [Fact]
    public async Task Handle_CreatesNothingWithoutMatchingAccounts()
    {
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create());

        var created = await CreateHandler().Handle(new SeedDefaultLedgerMappingsCommand(), CancellationToken.None);

        Assert.Equal(0, created);
    }

    private SeedDefaultLedgerMappingsCommandHandler CreateHandler() =>
        new(_harness.Templates, _harness.Accounts, _harness.MappingWriter, _harness.UnitOfWork.Object);
}
