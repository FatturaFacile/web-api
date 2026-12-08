// <copyright file="ItalianVatServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatServiceTests
{
    private readonly ItalianVatHarness _harness = new();

    [Fact]
    public async Task ProRata_PrefersTheYearThenThePreviousOne()
    {
        Assert.Equal(100, await _harness.ProRata.PercentageForAsync(2026, CancellationToken.None));

        var previous = new ItalianVatProRataRate(2025);
        previous.Record(1m, 2m, 50, definitive: false);
        _harness.Rates.Items.Add(previous);
        Assert.Equal(50, await _harness.ProRata.PercentageForAsync(2026, CancellationToken.None));
        previous.Record(3m, 5m, 60, definitive: true);
        Assert.Equal(60, await _harness.ProRata.PercentageForAsync(2026, CancellationToken.None));

        var current = new ItalianVatProRataRate(2026);
        current.Record(7m, 10m, 70, definitive: false);
        _harness.Rates.Items.Add(current);
        Assert.Equal(70, await _harness.ProRata.PercentageForAsync(2026, CancellationToken.None));
        current.Record(9m, 10m, 90, definitive: true);
        Assert.Equal(90, await _harness.ProRata.PercentageForAsync(2026, CancellationToken.None));
    }

    [Fact]
    public async Task Provider_CreatesTheNineStandardSectionalsOnce()
    {
        var first = await _harness.Provider.ListAsync(null, CancellationToken.None);
        var second = await _harness.Provider.ListAsync("receipts", CancellationToken.None);

        Assert.Equal(["ACQ", "ACQ-NC", "ACQ-RC", "COR", "VEN", "VEN-AUT", "VEN-DIF", "VEN-NC", "MCT"], first.Select(s => s.Code));
        Assert.Equal("COR", Assert.Single(second).Code);
        Assert.Equal(9, _harness.Sections.Items.Count);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Provider_FindRefusesAnUnknownSectional()
    {
        var refusal = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Provider.FindAsync(Guid.CreateVersion7(), CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.SectionNotFound, refusal.Code);
    }

    [Fact]
    public async Task Numbering_LocksTheSectionalAndNeverReusesANumber()
    {
        var section = _harness.AddSection();
        _harness.AddEntry(section, 7).MarkDeleted(DateTime.UnixEpoch, null);

        var next = await _harness.Numbering.ReserveAsync(section, new DateOnly(2026, 3, 1), CancellationToken.None);
        var otherYear = await _harness.Numbering.ReserveAsync(section, new DateOnly(2027, 1, 1), CancellationToken.None);

        Assert.Equal((8, 1), (next.Number, otherYear.Number));
        Assert.Contains(section.Id, _harness.Store.Locked);
    }

    [Fact]
    public async Task Numbering_RefusesAClosedPeriod()
    {
        var section = _harness.AddSection();
        var range = new ItalianVatPrintRange(2026, new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 28), 1, 1, 1, 1, 1);
        _harness.Prints.Items.Add(new ItalianVatRegisterPrint(section, range, new ItalianVatPrintTotals(0m, 0m, 0m, "h"), DateTime.UnixEpoch, null));

        var refusal = await Assert.ThrowsAsync<ConflictException>(() => _harness.Numbering.ReserveAsync(section, new DateOnly(2026, 2, 28), CancellationToken.None));
        var open = await _harness.Numbering.ReserveAsync(section, new DateOnly(2026, 3, 1), CancellationToken.None);

        Assert.Equal((ItalianVatRefusals.PeriodLocked, "2026-02-28"), (refusal.Code, refusal.Parameters!["until"]));
        Assert.Equal(1, open.Number);
    }

    [Fact]
    public async Task Recorder_TakesTheKindOfTheSectionalAndTheProRata()
    {
        var section = _harness.AddSection("purchases", "ACQ-NC", "credit_note");
        var rate = new ItalianVatProRataRate(2026);
        rate.Record(1m, 2m, 50, definitive: false);
        _harness.Rates.Items.Add(rate);
        var input = new ItalianVatRegisterInput(new DateOnly(2026, 2, 1), 100m, new ItalianVatDocumentDetails(string.Empty)) { VatRate = 22m, ApplyProRata = true };

        var entry = await _harness.Recorder.RecordAsync(section, input, CancellationToken.None);

        Assert.Equal(("credit_note", 1, -11m, -11m, "pro_rata"), (entry.DocumentKind, entry.ProtocolNumber, entry.DeductibleVat, entry.NonDeductibleVat, entry.NonDeductibleReason));
        Assert.Same(entry, Assert.Single(_harness.Entries.Items));
    }

    [Fact]
    public async Task Recorder_FallsBackToOrdinaryWithoutASectionalKind()
    {
        var section = _harness.AddSection("receipts", "COR", kind: null);
        var input = new ItalianVatRegisterInput(new DateOnly(2026, 2, 1), 100m, new ItalianVatDocumentDetails(string.Empty)) { VatRate = 22m };

        var entry = await _harness.Recorder.RecordAsync(section, input, CancellationToken.None);

        Assert.Equal("ordinary", entry.DocumentKind);
    }

    [Fact]
    public async Task Recorder_RefusesGoodsAndInactiveSectionals()
    {
        var goods = _harness.AddSection("third_party_goods", "MCT", kind: null);
        var inactive = _harness.AddSection("sales", "OFF", active: false);
        var input = new ItalianVatRegisterInput(new DateOnly(2026, 2, 1), 100m, new ItalianVatDocumentDetails("ordinary")) { VatRate = 22m };

        var first = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Recorder.RecordAsync(goods, input, CancellationToken.None));
        var second = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Recorder.RecordAsync(inactive, input, CancellationToken.None));

        Assert.Equal((ItalianVatRefusals.SectionIsGoodsRegister, ItalianVatRefusals.SectionInactive), (first.Code, second.Code));
        Assert.Empty(_harness.Entries.Items);
    }
}
