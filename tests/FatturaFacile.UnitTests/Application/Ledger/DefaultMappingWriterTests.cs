// <copyright file="DefaultMappingWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Templates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DefaultMappingWriterTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task AddMissingAsync_CreatesAMappingLinkedToAnExistingTarget()
    {
        var source = _harness.AddAccount("1000");
        var target = _harness.AddAccount("22.02");

        var created = await _harness.MappingWriter.AddMissingAsync(Index(source, target), [Default("1000", "22.02")], "ch_kmu_pme", fallBackToSourceCompany: false, CancellationToken.None);

        Assert.Equal(1, created);
        var mapping = Assert.Single(_harness.Mappings.Added);
        Assert.Equal(target.Id, mapping.TargetAccountId);
        Assert.Equal("ch_kmu_pme", mapping.SourceStandard);
        Assert.Equal(_harness.CompanyId, mapping.CompanyId);
    }

    [Fact]
    public async Task AddMissingAsync_UsesTheTargetCodeWhenTheNameIsMissing()
    {
        var source = _harness.AddAccount("1000");

        _ = await _harness.MappingWriter.AddMissingAsync(Index(source), [Default("1000", "22.02", targetName: null)], "s", fallBackToSourceCompany: false, CancellationToken.None);

        Assert.Equal("22.02", Assert.Single(_harness.Mappings.Added).TargetAccountName);
    }

    [Fact]
    public async Task AddMissingAsync_SkipsDuplicatesUnknownSourcesAndIncompleteEntries()
    {
        var source = _harness.AddAccount("1000");
        _ = _harness.AddMapping(source, "exists", targetStandard: "it_general_ledger");
        var defaults = new[]
        {
            Default("1000", "exists"),
            Default("1000", "new"),
            Default("1000", "new"),
            Default("9999", "x"),
            Default("1000", string.Empty),
            Default("1000", "y", targetStandard: string.Empty),
        };

        var created = await _harness.MappingWriter.AddMissingAsync(Index(source), defaults, "s", fallBackToSourceCompany: false, CancellationToken.None);

        Assert.Equal(1, created);
    }

    [Fact]
    public async Task AddMissingAsync_FallsBackToTheCompanyOfTheSourceOnlyWhenAsked()
    {
        _harness.Companies.SetupGet(c => c.ActiveCompanyId).Returns((Guid?)null);
        var source = _harness.AddAccount("1000");

        _ = await _harness.MappingWriter.AddMissingAsync(Index(source), [Default("1000", "a")], "s", fallBackToSourceCompany: true, CancellationToken.None);
        _ = await _harness.MappingWriter.AddMissingAsync(Index(source), [Default("1000", "b")], "s", fallBackToSourceCompany: false, CancellationToken.None);

        Assert.Equal(source.CompanyId, _harness.Mappings.Added[0].CompanyId);
        Assert.Null(_harness.Mappings.Added[1].CompanyId);
    }

    [Fact]
    public async Task AddMissingAsync_RejectsNulls()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.MappingWriter.AddMissingAsync(null!, [], "s", fallBackToSourceCompany: false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.MappingWriter.AddMissingAsync(new Dictionary<string, LedgerAccount>(StringComparer.Ordinal), null!, "s", fallBackToSourceCompany: false, CancellationToken.None));
    }

    private static Dictionary<string, LedgerAccount> Index(params LedgerAccount[] accounts) =>
        accounts.ToDictionary(a => a.AccountCode, StringComparer.Ordinal);

    private static ChartTemplateMapping Default(string source, string target, string? targetName = "Name", string targetStandard = "it_general_ledger") =>
        new(source, target, targetName, targetStandard, MappingTypes.Direct, IsBidirectional: true, 100m, Notes: null);
}
