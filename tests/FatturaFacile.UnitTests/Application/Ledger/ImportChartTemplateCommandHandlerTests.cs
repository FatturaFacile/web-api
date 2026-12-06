// <copyright file="ImportChartTemplateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Templates;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ImportChartTemplateCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_RejectsAnUnknownKey() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new ImportChartTemplateCommand("bogus", null, null, "it"), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsAKnownKeyThatIsNotStored()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(new ImportChartTemplateCommand(ChartTemplateKeys.SwissSme, null, null, "it"), CancellationToken.None));

        Assert.NotEmpty(error.Errors);
    }

    [Fact]
    public async Task Handle_RejectsAnInactiveTemplate()
    {
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create(isActive: false));

        await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(new ImportChartTemplateCommand(ChartTemplateKeys.SwissSme, null, null, "it"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_CreatesTheAccountsTheHierarchyAndTheMappings()
    {
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create());

        var result = await CreateHandler().Handle(new ImportChartTemplateCommand(ChartTemplateKeys.SwissSme, null, null, "it"), CancellationToken.None);

        Assert.Equal(new ChartTemplateImportDto("ch_kmu_pme", 2, 0, 1), result);
        var header = _harness.Accounts.Items.Single(a => string.Equals(a.AccountCode, "1", StringComparison.Ordinal));
        var cash = _harness.Accounts.Items.Single(a => string.Equals(a.AccountCode, "10", StringComparison.Ordinal));
        Assert.Equal("Attivo", header.Name);
        Assert.Equal("Descrizione", header.Description);
        Assert.False(header.IsPostable);
        Assert.Equal(["CHF", "EUR"], header.AllowedCurrencies);
        Assert.Equal(header.Id, cash.ParentAccountId);
        Assert.Equal("1/10", cash.HierarchyPath);
        Assert.Equal("Cash", cash.Name);
        Assert.True(cash.IsSystem);
        Assert.True(cash.IsReconciliationAccount);
        Assert.Equal("cash", cash.ReportingClass);
        Assert.Equal("ch_kmu_pme", cash.TemplateCode);
        Assert.Equal("CHF", cash.Currency);
        var mapping = Assert.Single(_harness.Mappings.Added);
        Assert.Equal(cash.Id, mapping.SourceAccountId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UsesTheLanguageOfTheBodyBeforeTheLanguageOfTheRequest()
    {
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create());

        _ = await CreateHandler().Handle(new ImportChartTemplateCommand(ChartTemplateKeys.SwissSme, false, "en", "it"), CancellationToken.None);

        var header = _harness.Accounts.Items.Single(a => string.Equals(a.AccountCode, "1", StringComparison.Ordinal));
        Assert.Equal("Assets", header.Name);
        Assert.Empty(_harness.Mappings.Added);
    }

    [Fact]
    public async Task Handle_SkipsTheCodesThatExist()
    {
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create());
        var existing = _harness.AddAccount("1");

        var result = await CreateHandler().Handle(new ImportChartTemplateCommand(ChartTemplateKeys.SwissSme, null, null, "it"), CancellationToken.None);

        Assert.Equal(1, result.Created);
        Assert.Equal(1, result.Skipped);
        var cash = _harness.Accounts.Items.Single(a => string.Equals(a.AccountCode, "10", StringComparison.Ordinal));
        Assert.Equal(existing.Id, cash.ParentAccountId);
    }

    private ImportChartTemplateCommandHandler CreateHandler() =>
        new(_harness.Templates, _harness.Accounts, _harness.MappingWriter, _harness.UnitOfWork.Object);
}
