// <copyright file="ExportDatevQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportDatevQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Fact]
    public async Task Handle_WritesARowPerJournalLineWithTheCounterAccount()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var file = await Handler().Handle(new ExportDatevQuery(March, EndOfMarch, null, null, null), CancellationToken.None);
        var rows = Rows(file);
        var cells = rows.Skip(2).Select(r => r.Split(';')).ToList();

        Assert.Equal("EXTF_Buchungsstapel_20260301_20260331.csv", file.FileName);
        Assert.StartsWith("\"EXTF\";510;21;\"Buchungsstapel\";12;20270115100000000;;\"FF\";\"\";\"\";1001;1;20260101;4;20260301;20260331;\"\";\"\";1;0;0;", rows[0], StringComparison.Ordinal);
        Assert.Equal(3, cells.Count);
        Assert.Equal([("1220,00", "S", "1100", "4000"), ("1000,00", "H", "4000", "1100"), ("220,00", "H", "2200", "1100")], cells.Select(c => (c[0], c[1], c[6], c[7])));
        Assert.All(cells, c => Assert.Equal(14, c.Length));
        Assert.All(cells, c => Assert.Equal("1003", c[9]));
        Assert.All(cells, c => Assert.Equal("\"Sale\"", c[13]));
        Assert.All(cells, c => Assert.StartsWith("\"", c[10], StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_UsesTheRequestedNumbersAndAccountLength()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var file = await Handler().Handle(new ExportDatevQuery(March, EndOfMarch, 4711, 22, 6), CancellationToken.None);
        var rows = Rows(file);

        Assert.Contains(";4711;22;20260101;6;", rows[0], StringComparison.Ordinal);
        Assert.Equal("110000", rows[2].Split(';')[6]);
    }

    [Fact]
    public async Task Handle_LeavesOutOtherDaysAndDraftsAndOrdersTheRest()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Admin);
        _ = await _harness.Vat.Post(new DateOnly(2026, 3, 20), "Late", [Line(_harness.Vat.Journals.Debit.Id, 20m, 0m), Line(_harness.Vat.Journals.Credit.Id, 0m, 20m)]);
        _ = await _harness.Vat.Post(new DateOnly(2026, 3, 5), "Early", [Line(_harness.Vat.Journals.Debit.Id, 10m, 0m), Line(_harness.Vat.Journals.Credit.Id, 0m, 10m)]);
        _ = await _harness.Vat.Post(new DateOnly(2026, 4, 5), "Next month", [Line(_harness.Vat.Journals.Debit.Id, 30m, 0m), Line(_harness.Vat.Journals.Credit.Id, 0m, 30m)]);
        _ = await _harness.PostDraftAsync(new DateOnly(2026, 3, 6));

        var file = await Handler().Handle(new ExportDatevQuery(March, EndOfMarch, null, null, null), CancellationToken.None);
        var cells = Rows(file).Skip(2).Select(r => r.Split(';')).ToList();

        Assert.Equal(["10,00", "10,00", "20,00", "20,00"], cells.Select(c => c[0]));
        Assert.Equal(["0503", "0503", "2003", "2003"], cells.Select(c => c[9]));
    }

    [Fact]
    public async Task Handle_WritesTheTextInLatin1AndDoublesTheQuotes()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = await _harness.Vat.Post(new DateOnly(2026, 3, 5), "Müller \"Büro\"", [Line(_harness.Vat.Journals.Debit.Id, 10m, 0m), Line(_harness.Vat.Journals.Credit.Id, 0m, 10m)]);

        var file = await Handler().Handle(new ExportDatevQuery(March, EndOfMarch, null, null, null), CancellationToken.None);

        Assert.Contains(0xFC, file.Content.ToArray().Select(b => (int)b));
        Assert.Contains("\"Müller \"\"Büro\"\"\"", Encoding.Latin1.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_WithoutJournalsWritesTheHeaderOnly()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);

        var file = await Handler().Handle(new ExportDatevQuery(March, EndOfMarch, null, null, null), CancellationToken.None);

        Assert.Equal(2, Rows(file).Length);
    }

    [Fact]
    public Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportDatevQuery(March, EndOfMarch, null, null, null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit };

    private static string[] Rows(FatturaFacile.Application.Ledger.Export.LedgerExportFile file) =>
        Encoding.Latin1.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

    private ExportDatevQueryHandler Handler() =>
        new(
            _harness.Ledger.Access,
            _harness.Vat.Journals.Entries,
            _harness.Vat.Journals.Lines,
            _harness.Ledger.Accounts,
            _harness.Vat.Journals.Currency,
            _harness.Ledger.Clock.Object);
}
