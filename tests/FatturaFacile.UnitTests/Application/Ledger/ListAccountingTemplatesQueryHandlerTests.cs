// <copyright file="ListAccountingTemplatesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListAccountingTemplatesQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheActiveTemplatesByCode()
    {
        _ = _harness.AddTemplate("B_OWN", _harness.Tenant.Id);
        _ = _harness.AddTemplate("A_SYSTEM", tenantId: null, system: true);
        var inactive = _harness.AddTemplate("C_OFF", _harness.Tenant.Id);
        inactive.Apply(LedgerHarness.TemplateValues("C_OFF") with { IsActive = false });

        var result = await CreateHandler().Handle(new ListAccountingTemplatesQuery("it-CH"), CancellationToken.None);

        Assert.Equal(["A_SYSTEM", "B_OWN"], result.Select(t => t.Code));
        Assert.Equal("Nome A_SYSTEM", result[0].Name);
    }

    [Fact]
    public async Task Handle_FiltersByCategory()
    {
        _ = _harness.AddTemplate("A", _harness.Tenant.Id);
        var other = _harness.AddTemplate("B", _harness.Tenant.Id);
        other.Apply(LedgerHarness.TemplateValues("B") with { Category = "payroll" });

        var filtered = await CreateHandler().Handle(new ListAccountingTemplatesQuery("en", "payroll"), CancellationToken.None);
        var blank = await CreateHandler().Handle(new ListAccountingTemplatesQuery("en", string.Empty), CancellationToken.None);

        Assert.Equal(["B"], filtered.Select(t => t.Code));
        Assert.Equal(2, blank.Count);
    }

    private ListAccountingTemplatesQueryHandler CreateHandler() => new(_harness.AccountingTemplates);
}
