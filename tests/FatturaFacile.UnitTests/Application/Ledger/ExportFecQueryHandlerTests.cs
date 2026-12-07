// <copyright file="ExportFecQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Fec;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportFecQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_ExportsThePostedEntriesOfTheYearInOrder()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.Ledger.Tenant.SetFiscalIdentifiers(fiscalCode: null, "FR12123456789", uidNumber: null);
        var late = _harness.Reports.AddPair(new DateOnly(2026, 3, 1), _harness.Reports.Cash, _harness.Reports.Sales, 20m);
        var early = _harness.Reports.AddPair(new DateOnly(2026, 2, 1), _harness.Reports.Cash, _harness.Reports.Sales, 10m);
        late.AssignNumber(_harness.Year.Id, 2);
        early.AssignNumber(_harness.Year.Id, 1);

        var file = await Handler().Handle(new ExportFecQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);
        var rows = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("123456789FEC20261231.txt", file.FileName);
        Assert.Equal(5, rows.Length);
        Assert.Equal(["1", "1", "2", "2"], rows.Skip(1).Select(r => r.Split('\t')[2]));
        Assert.Equal(["20260201", "20260201", "20260301", "20260301"], rows.Skip(1).Select(r => r.Split('\t')[3]));
    }

    [Fact]
    public async Task Handle_LeavesOutOtherBooksDraftsAndOtherYears()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
        var posted = _harness.Reports.AddPair(new DateOnly(2026, 2, 1), _harness.Reports.Cash, _harness.Reports.Sales, 10m);
        var tax = _harness.Reports.AddEntry(new DateOnly(2026, 2, 2), [new Leg(_harness.Reports.Cash, Debit: 5m), new Leg(_harness.Reports.Sales, Credit: 5m)], ledger: JournalTypes.TaxLedger);
        var draft = _harness.Reports.AddEntry(new DateOnly(2026, 2, 3), [new Leg(_harness.Reports.Cash, Debit: 6m), new Leg(_harness.Reports.Sales, Credit: 6m)], status: JournalStatuses.Draft);
        var other = _harness.Reports.AddPair(new DateOnly(2025, 2, 4), _harness.Reports.Cash, _harness.Reports.Sales, 7m);
        posted.AssignNumber(_harness.Year.Id, 1);
        tax.AssignNumber(_harness.Year.Id, 2);
        draft.AssignNumber(_harness.Year.Id, 3);
        other.AssignNumber(Guid.NewGuid(), 1);

        var file = await Handler().Handle(new ExportFecQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);
        var rows = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, rows.Length);
        Assert.All(rows.Skip(1), r => Assert.Contains("20260201", r, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_WithoutEntriesOrTenantIdentifiersWritesTheHeaderAndTheUnknownSiren()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Admin);

        var file = await Handler().Handle(new ExportFecQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal("000000000FEC20261231.txt", file.FileName);
        Assert.Single(Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public async Task Handle_WithoutAnActiveTenantUsesTheUnknownSiren()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
        var handler = new ExportFecQueryHandler(
            _harness.Ledger.Access,
            _harness.Calendar,
            _harness.Reports.Journals.Entries,
            _harness.Reports.Journals.Lines,
            _harness.Ledger.Accounts,
            _harness.Ledger.Tenants,
            NoTenant(),
            _harness.Reports.Journals.Currency);

        var file = await handler.Handle(new ExportFecQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal("000000000FEC20261231.txt", file.FileName);
    }

    [Fact]
    public async Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportFecQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None));

        Assert.Equal(LedgerSettingsErrors.AccountingRoleRequired, error.Code);
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownYear()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportFecQuery { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static FatturaFacile.Application.Abstractions.ITenantProvider NoTenant()
    {
        var provider = new Mock<FatturaFacile.Application.Abstractions.ITenantProvider>();
        provider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        return provider.Object;
    }

    private ExportFecQueryHandler Handler() =>
        new(
            _harness.Ledger.Access,
            _harness.Calendar,
            _harness.Reports.Journals.Entries,
            _harness.Reports.Journals.Lines,
            _harness.Ledger.Accounts,
            _harness.Ledger.Tenants,
            _harness.Ledger.TenantProvider.Object,
            _harness.Reports.Journals.Currency);
}
