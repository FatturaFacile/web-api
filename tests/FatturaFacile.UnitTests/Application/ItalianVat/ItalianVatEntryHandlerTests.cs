// <copyright file="ItalianVatEntryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatEntryHandlerTests
{
    private readonly ItalianVatHarness _harness = new();

    private RecordItalianVatEntryCommandHandler Record => new(_harness.Sections, _harness.Contacts, _harness.Recorder, _harness.Mapper);

    private ReverseItalianVatEntryCommandHandler Reverse => new(_harness.Entries, _harness.Provider, _harness.Numbering, _harness.UnitOfWork.Object, _harness.Mapper);

    private DeleteItalianVatEntryCommandHandler Delete => new(_harness.Entries, _harness.UnitOfWork.Object);

    [Fact]
    public async Task Record_CopiesTheDocument()
    {
        var section = _harness.AddSection();
        var contact = new Contact(ContactTypes.Customer, "IT");
        _harness.Contacts.Items.Add(contact);
        var command = new RecordItalianVatEntryCommand
        {
            SectionId = section.Id,
            EntryDate = new DateOnly(2026, 2, 1),
            DocumentDate = new DateOnly(2026, 1, 31),
            DocumentNumber = "7",
            DocumentTypeCode = "TD01",
            ContactId = contact.Id,
            CounterpartyName = "Bianchi",
            CounterpartyVat = "IT123",
            TaxableAmount = 100m,
            VatRate = 22m,
            SourceType = "manual",
            SourceId = Guid.CreateVersion7(),
            Notes = "n",
        };

        var entry = await Record.Handle(command, CancellationToken.None);

        Assert.Equal((1, "ordinary", "7", "TD01", "Bianchi", "IT123", "n"), (entry.ProtocolNumber, entry.DocumentKind, entry.DocumentNumber, entry.DocumentTypeCode, entry.CounterpartyName, entry.CounterpartyVat, entry.Notes));
        Assert.Equal((contact.Id, command.SourceId, "manual", false), (entry.ContactId, entry.SourceId, entry.SourceType, entry.IsLocked));
        Assert.Equal((100m, 22m, 122m), (entry.TaxableAmount, entry.VatAmount, entry.GrossAmount));
    }

    [Fact]
    public async Task Record_RefusesEveryUnknownReferenceTogether()
    {
        var command = new RecordItalianVatEntryCommand
        {
            SectionId = Guid.CreateVersion7(),
            ContactId = Guid.CreateVersion7(),
            BranchId = Guid.CreateVersion7(),
            SeparateVatActivityArt36Id = Guid.CreateVersion7(),
            EntryDate = new DateOnly(2026, 2, 1),
            TaxableAmount = 1m,
        };

        var refusal = await Assert.ThrowsAsync<RequestValidationException>(() => Record.Handle(command, CancellationToken.None));

        Assert.Equal(["branch_id", "contact_id", "section_id", "separate_vat_activity_art36_id"], refusal.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Reverse_AddsTheOppositeLine()
    {
        var section = _harness.AddSection();
        var original = _harness.AddEntry(section, 1);
        original.AttachPrint(Guid.CreateVersion7());

        var reversal = await Reverse.Handle(new ReverseItalianVatEntryCommand(original.Id) { EntryDate = new DateOnly(2026, 3, 1) }, CancellationToken.None);
        var explained = await Reverse.Handle(new ReverseItalianVatEntryCommand(original.Id) { EntryDate = new DateOnly(2026, 3, 2), Reason = "wrong" }, CancellationToken.None);

        Assert.Equal((2, -100m, -22m, -122m, "Reversal of protocol 1"), (reversal.ProtocolNumber, reversal.TaxableAmount, reversal.VatAmount, reversal.GrossAmount, reversal.Notes));
        Assert.Equal(("vat_register_entry", original.Id, false), (reversal.SourceType, reversal.SourceId, reversal.IsLocked));
        Assert.Equal((3, "wrong"), (explained.ProtocolNumber, explained.Notes));
    }

    [Fact]
    public async Task Reverse_RefusesAnUnknownLine()
    {
        var refusal = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Reverse.Handle(new ReverseItalianVatEntryCommand(Guid.CreateVersion7()) { EntryDate = new DateOnly(2026, 3, 1) }, CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.EntryNotFound, refusal.Code);
    }

    [Fact]
    public async Task Delete_RemovesAnOpenLineOnly()
    {
        var section = _harness.AddSection();
        var open = _harness.AddEntry(section, 1);
        var printed = _harness.AddEntry(section, 2);
        printed.AttachPrint(Guid.CreateVersion7());

        _ = await Delete.Handle(new DeleteItalianVatEntryCommand(open.Id), CancellationToken.None);
        var locked = await Assert.ThrowsAsync<ConflictException>(() => Delete.Handle(new DeleteItalianVatEntryCommand(printed.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Delete.Handle(new DeleteItalianVatEntryCommand(open.Id), CancellationToken.None));

        Assert.Equal(ItalianVatRefusals.EntryLocked, locked.Code);
        Assert.Same(printed, Assert.Single(_harness.Entries.Items));
    }

    [Fact]
    public async Task Register_TotalsByRateAndNatureInProtocolOrder()
    {
        var section = _harness.AddSection("purchases", "ACQ");
        foreach (var (rate, nature, day) in new (decimal, string?, int)[] { (22m, null, 3), (4m, null, 1), (0m, "N4", 2), (22m, null, 4) })
        {
            var input = new ItalianVatRegisterInput(new DateOnly(2026, 2, day), 100m, new(string.Empty)) { VatRate = rate, VatNature = nature };
            _ = await _harness.Recorder.RecordAsync(section, input, CancellationToken.None);
        }

        var handler = new GetItalianVatRegisterQueryHandler(_harness.Provider, _harness.Entries, _harness.Mapper);
        var register = await handler.Handle(new GetItalianVatRegisterQuery(section.Id, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 3)), CancellationToken.None);

        Assert.Equal((section.Id, "ACQ", "purchases"), (register.Section.Id, register.Section.Code, register.Section.RegisterType));
        Assert.Equal([1, 2, 3], register.Entries.Select(e => e.ProtocolNumber));
        Assert.Equal([4m, 22m], register.ByRate.Select(r => r.Rate));
        Assert.Equal((1, 100m, 22m, 22m, 0m), (register.ByRate[1].Count, register.ByRate[1].Taxable, register.ByRate[1].Vat, register.ByRate[1].DeductibleVat, register.ByRate[1].NonDeductibleVat));
        Assert.Equal(("N4", 1, 100m), (register.ByNature[0].Nature, register.ByNature[0].Count, register.ByNature[0].Taxable));
        Assert.Equal((300m, 26m, 26m, 0m, 326m), (register.Totals.Taxable, register.Totals.Vat, register.Totals.DeductibleVat, register.Totals.NonDeductibleVat, register.Totals.Gross));
    }

    [Fact]
    public void Validators_CheckTheFields()
    {
        var empty = new RecordItalianVatEntryCommandValidator().Validate(new RecordItalianVatEntryCommand());
        var wrong = new RecordItalianVatEntryCommandValidator().Validate(new RecordItalianVatEntryCommand
        {
            SectionId = Guid.Empty,
            EntryDate = new DateOnly(2026, 1, 1),
            TaxableAmount = -1m,
            VatAmount = -1m,
            VatRate = 101m,
            DeductionPercentage = -1m,
            DocumentKind = "x",
            NonDeductibleReason = "x",
            DocumentNumber = new string('a', 51),
            DocumentTypeCode = new string('a', 5),
            CounterpartyName = new string('a', 201),
            CounterpartyVat = new string('a', 31),
            VatNature = new string('a', 7),
            SourceType = new string('a', 41),
            Notes = new string('a', 2001),
        });
        var reversal = new ReverseItalianVatEntryCommandValidator().Validate(new ReverseItalianVatEntryCommand(Guid.Empty) { Reason = new string('a', 201) });
        var missingPeriod = new GetItalianVatRegisterQueryValidator().Validate(new GetItalianVatRegisterQuery(Guid.Empty, null, null));
        var reversedPeriod = new GetItalianVatRegisterQueryValidator().Validate(new GetItalianVatRegisterQuery(Guid.Empty, new DateOnly(2026, 2, 2), new DateOnly(2026, 2, 1)));

        Assert.Equal(["section_id", "entry_date", "taxable_amount"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(13, wrong.Errors.Count);
        Assert.Equal(["entry_date", "reason"], reversal.Errors.Select(e => e.PropertyName));
        Assert.Equal(["from", "to"], missingPeriod.Errors.Select(e => e.PropertyName));
        Assert.Equal("to", Assert.Single(reversedPeriod.Errors).PropertyName);
    }
}
