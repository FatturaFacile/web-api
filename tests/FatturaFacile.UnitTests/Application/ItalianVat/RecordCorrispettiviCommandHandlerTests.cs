// <copyright file="RecordCorrispettiviCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Bridge;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class RecordCorrispettiviCommandHandlerTests
{
    private readonly ItalianVatHarness _harness = new();

    private static RecordCorrispettiviCommand February => new() { From = new DateOnly(2026, 2, 1), To = new DateOnly(2026, 2, 28) };

    private RecordCorrispettiviCommandHandler Handler => new(
        _harness.Days,
        _harness.Provider,
        _harness.Recorder,
        _harness.Store,
        _harness.UnitOfWork.Object,
        NullLogger<RecordCorrispettiviCommandHandler>.Instance);

    [Fact]
    public async Task RecordsOnceAndReportsWhatCannotBeRecorded()
    {
        var charged = AddDay(1, 22m, 100m, 22m);
        _ = AddDay(2, 0m, 50m, 0m, "N4");
        var withoutNature = AddDay(3, 0m, 10m, 0m);
        var mismatch = AddDay(4, 10m, 100m, 30m);
        _ = AddDay(5, 22m, 0m, 0m);

        var first = await Handler.Handle(February, CancellationToken.None);
        var second = await Handler.Handle(February, CancellationToken.None);

        Assert.Equal((2, 0), (first.Recorded, first.Existing));
        Assert.Equal((0, 2), (second.Recorded, second.Existing));
        Assert.Equal(["vat_nature_required", "vat_amount_mismatch"], first.Skipped.Select(s => s.Code));
        Assert.Equal([withoutNature.Id, mismatch.Id], first.Skipped.Select(s => s.Params.Id));
        Assert.Equal(("daily_corrispettivo", "0.00"), (first.Skipped[0].Params.Source, first.Skipped[0].Params.Rate));
        var line = _harness.Entries.Items[0];
        Assert.Equal(("COR-2026-02-01", charged.Id, "receipts", 100m, 22m), (line.DocumentNumber, line.SourceId, line.RegisterType, line.TaxableAmount, line.VatAmount));
        Assert.Equal("N4", _harness.Entries.Items[1].VatNature);
        _harness.Transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task ReportsASaveFailure()
    {
        _ = _harness.AddSection("receipts", "COR", kind: null);
        _ = AddDay(1, 22m, 100m, 22m);
        _harness.UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new UniqueConstraintViolationException("taken", new InvalidOperationException()));

        var result = await Handler.Handle(February, CancellationToken.None);

        Assert.Equal((0, "record_failed"), (result.Recorded, Assert.Single(result.Skipped).Code));
    }

    [Fact]
    public async Task RefusesWithoutAnActiveReceiptsSectional()
    {
        _ = _harness.AddSection("receipts", "COR", kind: null, active: false);
        _ = AddDay(1, 22m, 100m, 22m);

        var refusal = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler.Handle(February, CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.SectionNotFound, refusal.Code);
    }

    [Fact]
    public async Task AnEmptyPeriodRecordsNothing()
    {
        var result = await Handler.Handle(February, CancellationToken.None);

        Assert.Equal((0, 0, 0), (result.Recorded, result.Existing, result.Skipped.Count));
    }

    [Fact]
    public void Validator_ChecksThePeriod()
    {
        var validator = new RecordCorrispettiviCommandValidator();

        var missing = validator.Validate(new RecordCorrispettiviCommand());
        var reversed = validator.Validate(new RecordCorrispettiviCommand { From = new DateOnly(2026, 2, 2), To = new DateOnly(2026, 2, 1) });

        Assert.Equal(["from", "to"], missing.Errors.Select(e => e.PropertyName));
        Assert.Equal("to", Assert.Single(reversed.Errors).PropertyName);
        Assert.True(validator.Validate(February).IsValid);
    }

    private DailyCorrispettivo AddDay(int day, decimal rate, decimal net, decimal tax, string nature = "")
    {
        var row = new DailyCorrispettivo(new DateOnly(2026, 2, day), rate, nature);
        row.Close(net, tax, 1, DateTime.UnixEpoch);
        _harness.Days.Items.Add(row);
        return row;
    }
}
