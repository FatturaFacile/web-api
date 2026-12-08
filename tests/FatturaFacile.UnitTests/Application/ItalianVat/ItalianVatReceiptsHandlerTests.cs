// <copyright file="ItalianVatReceiptsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Receipts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatReceiptsHandlerTests
{
    private static readonly DateOnly Day = new(2026, 2, 10);

    private readonly ItalianVatHarness _harness = new();

    private readonly InMemoryRepository<ItalianVatVentilation> _ventilations = new();

    private RegisterItalianVatVentilationCommandHandler Ventilate =>
        new(_harness.Provider, _ventilations, _harness.Recorder, _harness.Clock.Object, _harness.UnitOfWork.Object, _harness.Mapper);

    private RegisterItalianVatReceiptsByRateCommandHandler ByRate => new(_harness.Provider, _harness.Recorder, _harness.Mapper);

    [Fact]
    public async Task Ventilation_RecordsOneLinePerRate()
    {
        var command = new RegisterItalianVatVentilationCommand { EntryDate = Day, GrossTakings = 100m, PurchaseBasis = [new(22m, 3m), new(0m, 1m, "N4")] };

        var result = await Ventilate.Handle(command, CancellationToken.None);

        var stored = Assert.Single(_ventilations.Items);
        Assert.Equal((stored.Id, 100m, Day), (result.Ventilation.Id, result.Ventilation.GrossTakings, result.Ventilation.EntryDate));
        Assert.Equal("2026-04-10T08:00:00+00:00", result.Ventilation.RegisteredAt);
        Assert.Equal([1, 2], result.Entries.Select(e => e.ProtocolNumber));
        Assert.All(result.Entries, e => Assert.Equal(("COR-20260210", "vat_ventilation", stored.Id), (e.DocumentNumber, e.SourceType, e.SourceId)));
        Assert.Equal(("Ventilation 75.00%", "N4"), (result.Entries[0].Notes, result.Entries[1].VatNature));
    }

    [Fact]
    public async Task ByRate_ScorporatesTheVat()
    {
        var section = _harness.AddSection(ItalianVatVocabulary.Receipts, "COR2", kind: null);
        var command = new RegisterItalianVatReceiptsByRateCommand(Day, [new(22m, 122m), new(0m, 10m, "N4")], section.Id);

        var entries = await ByRate.Handle(command, CancellationToken.None);

        Assert.Equal((100m, 22m, 122m, "ordinary"), (entries[0].TaxableAmount, entries[0].VatAmount, entries[0].GrossAmount, entries[0].DocumentKind));
        Assert.Equal((10m, 0m, "N4", null), (entries[1].TaxableAmount, entries[1].VatAmount, entries[1].VatNature, entries[1].SourceType));
    }

    [Fact]
    public async Task ByRate_RefusesTheWrongSectional()
    {
        var sales = _harness.AddSection();

        var wrong = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => ByRate.Handle(new(Day, [new(22m, 1m)], sales.Id), CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => ByRate.Handle(new(Day, [new(22m, 1m)], Guid.CreateVersion7()), CancellationToken.None));
        var none = await Assert.ThrowsAsync<EntityNotFoundException>(() => ByRate.Handle(new(Day, [new(22m, 1m)], null), CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.SectionNotReceipts, wrong.Code);
        Assert.Equal((ItalianVatRefusals.SectionNotFound, ItalianVatRefusals.SectionNotFound), (unknown.Code, none.Code));
    }

    [Fact]
    public async Task Preview_ReturnsTheSplit()
    {
        var handler = new PreviewItalianVatVentilationQueryHandler();

        var result = await handler.Handle(new() { EntryDate = Day, GrossTakings = 122m, PurchaseBasis = [new(22m, 1m)] }, CancellationToken.None);

        Assert.Equal((100m, 22m), (result.TotalTaxable, result.TotalVat));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Ventilate.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ByRate.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void VentilationValidators_NameTheFields()
    {
        var empty = new RegisterItalianVatVentilationCommandValidator().Validate(new RegisterItalianVatVentilationCommand());
        var lines = new PreviewItalianVatVentilationQueryValidator().Validate(
            new PreviewItalianVatVentilationQuery { EntryDate = Day, GrossTakings = 0m, PurchaseBasis = [new(101m, -1m, "TOOLONG"), new(null, null)] });

        Assert.Equal(["entry_date", "gross_takings", "purchase_basis"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(
            ["gross_takings", "purchase_basis.0.rate", "purchase_basis.0.amount", "purchase_basis.0.nature", "purchase_basis.1.rate", "purchase_basis.1.amount"],
            lines.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void ByRateValidator_NamesTheFields()
    {
        var validator = new RegisterItalianVatReceiptsByRateCommandValidator();

        var empty = validator.Validate(new RegisterItalianVatReceiptsByRateCommand(null, [], null));
        var lines = validator.Validate(new RegisterItalianVatReceiptsByRateCommand(Day, [new(-1m, 0m, "TOOLONG")], null));

        Assert.Equal(["entry_date", "lines"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["lines.0.rate", "lines.0.gross", "lines.0.nature"], lines.Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(new RegisterItalianVatReceiptsByRateCommand(Day, [new(0m, 1m)], null)).IsValid);
    }
}
