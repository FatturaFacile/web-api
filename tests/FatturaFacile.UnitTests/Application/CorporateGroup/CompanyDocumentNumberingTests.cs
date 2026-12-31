// <copyright file="CompanyDocumentNumberingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.CorporateGroup;

public sealed class CompanyDocumentNumberingTests
{
    [Fact]
    public async Task Next_CountsByCompanySeriesAndYear()
    {
        var company = Guid.NewGuid();
        var sequences = new InMemoryRepository<CompanyDocumentSequence>(
            new CompanyDocumentSequence { CompanyId = company, SeriesCode = "ICSI", Year = 2026, LastNumber = 7 });
        var numbering = new CompanyDocumentNumbering(sequences);

        var next = await numbering.NextAsync(company, "ICSI", 2026, CancellationToken.None);
        var after = await numbering.NextAsync(company, "ICSI", 2026, CancellationToken.None);
        var other = await numbering.NextAsync(company, "ICPI", 2026, CancellationToken.None);

        Assert.Equal("ICSI-2026-00008", next);
        Assert.Equal("ICSI-2026-00009", after);
        Assert.Equal("ICPI-2026-00001", other);
        Assert.Single(sequences.Added);
    }

    [Fact]
    public async Task Scope_IsRestored_AlsoWhenTheWorkFails()
    {
        var active = Guid.NewGuid();
        var scope = new Mock<ICompanyBranchProvider>();
        _ = scope.SetupGet(s => s.ActiveCompanyId).Returns(active);

        _ = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new CorporateCompanyScope(scope.Object).RunAsync<bool>(companyId: null, () => throw new InvalidOperationException()));

        scope.Verify(s => s.SetCompanyScope(null, null), Times.Once);
        scope.Verify(s => s.SetCompanyScope(active, null), Times.Once);
    }
}
