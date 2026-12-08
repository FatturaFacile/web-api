// <copyright file="DetectBezugsteuerCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class DetectBezugsteuerCommandHandlerTests
{
    private static readonly DateOnly Day = new(2026, 2, 10);

    private readonly SwissVatHarness _world = new();
    private readonly InMemoryRepository<PassiveInvoiceLine> _lines = new();
    private readonly InMemoryRepository<JournalEntry> _journals = new();
    private readonly InMemoryRepository<JournalLine> _journalLines = new();
    private readonly InMemoryRepository<Contact> _contacts = new();

    [Fact]
    public async Task Handle_DetectsForeignSupplierInvoicesOnce()
    {
        var german = Supplier("DE", "Cloud GmbH");
        var swiss = Supplier("CH", "Lokal AG");
        var foreign = Invoice(german.Id, "A-1", 200m, 0m);
        foreign.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, "EUR");
        foreign.SetTerms(null, 0.5m);
        _lines.Items.Add(new PassiveInvoiceLine(foreign.Id, 1, "Hosting plan", 200m, 200m, 0m));
        var totalOnly = Invoice(german.Id, "A-2", 0m, 0m, total: 50m);
        _ = Invoice(swiss.Id, "B-1", 100m, 0m);
        _ = Invoice(german.Id, "A-3", 100m, 8.1m);
        _ = Invoice(german.Id, "A-4", 100m, 0m, documentType: PassiveInvoiceStatuses.CreditNoteDocumentType);
        _ = Invoice(german.Id, "A-5", 0m, 0m);
        _ = Invoice(Guid.NewGuid(), "C-1", 100m, 0m);

        var found = await Handle();
        var again = await Handle();

        Assert.Equal(["A-1", "A-2"], found.Select(e => e.InvoiceNumber));
        var first = found[0];
        Assert.Equal(("passive_invoice", foreign.Id, "EUR", "200.00", "100.00", "8.10", "software_cloud", "auto_detected", "detected"), (first.SourceDocumentType, first.SourceDocumentId, first.Currency, first.OriginalNetAmount, first.NetAmountChf, first.TaxAmountChf, first.ServiceCategory, first.DetectionSource, first.Status));
        Assert.Equal("Hosting plan", first.Description);
        Assert.Equal("Foreign supplier (DE) without domestic Swiss MWST", first.DetectionReason);
        Assert.Equal((totalOnly.Id, "50.00", "Invoice A-2"), (found[1].SourceDocumentId, found[1].NetAmountChf, found[1].Description));
        Assert.Empty(again);
    }

    [Fact]
    public async Task Handle_DetectsPostedReverseChargeJournalLines()
    {
        var german = Supplier("FR", "Conseil SARL");
        var swiss = Supplier("LI", "Vaduz AG");
        var anonymous = Journal("J-1", posted: true);
        Line(anonymous, 1, 100m, null, null);
        Line(anonymous, 2, 999m, null, null);
        var partnered = Journal("J-2", posted: true, documentNumber: "DOC-2");
        Line(partnered, 1, 200m, german.Id, 2.6m);
        Line(Journal("J-3", posted: false), 1, 100m, null, null);
        Line(Journal("J-4", posted: true), 1, 100m, swiss.Id, null);
        Line(Journal("J-5", posted: true), 1, 0m, null, null);

        var found = await Handle();
        var again = await Handle();

        Assert.Equal(["J-1", "DOC-2"], found.Select(e => e.InvoiceNumber).Order(StringComparer.Ordinal).Reverse());
        var unknown = found.Single(e => e.SourceDocumentId == anonymous.Id);
        Assert.Equal(("journal_entry", "DE", "Foreign Service Provider", "100.00", "8.10"), (unknown.SourceDocumentType, unknown.SupplierCountry, unknown.SupplierName, unknown.NetAmountChf, unknown.TaxAmountChf));
        var known = found.Single(e => e.SourceDocumentId == partnered.Id);
        Assert.Equal(("FR", "Conseil SARL", "2.60", "5.20"), (known.SupplierCountry, known.SupplierName, known.VatRatePercent, known.TaxAmountChf));
        Assert.Empty(again);
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private Contact Supplier(string country, string name)
    {
        var contact = new Contact(ContactTypes.Supplier, country);
        contact.SetLegalProfile(null, name, null, null);
        _contacts.Items.Add(contact);
        return contact;
    }

    private PassiveInvoice Invoice(Guid supplier, string number, decimal net, decimal tax, decimal? total = null, string documentType = PassiveInvoiceStatuses.InvoiceDocumentType)
    {
        var invoice = new PassiveInvoice(supplier, number, Day);
        invoice.SetKind(documentType, "CHF");
        invoice.SetAmounts(total ?? (net + tax), net, tax, 0m, 0m, 0m);
        _world.SupplierInvoices.Items.Add(invoice);
        return invoice;
    }

    private JournalEntry Journal(string number, bool posted, string? documentNumber = null)
    {
        var journal = new JournalEntry(Guid.NewGuid(), number, Day, Day, "Purchase", "01", "general");
        journal.LinkSource(null, null, documentNumber, null, null, null);
        if (posted)
        {
            journal.Post(DateTime.UtcNow, null);
        }

        _journals.Items.Add(journal);
        return journal;
    }

    private void Line(JournalEntry journal, int number, decimal vatBase, Guid? partner, decimal? rate)
    {
        var line = new JournalLine(journal.Id, Day, number, Guid.NewGuid(), "Beratung", 100m, 0m, "CHF", 1m, null, null);
        line.Partner(partner is null ? null : "supplier", partner);
        line.Vat(null, vatBase, 0m, rate, DetectBezugsteuerCommandHandler.ReverseChargeTreatment);
        _journalLines.Items.Add(line);
    }

    private Task<IReadOnlyList<SwissVatBezugsteuerDto>> Handle() =>
        Handler().Handle(new DetectBezugsteuerCommand { PeriodFrom = new DateOnly(2026, 1, 1), PeriodTo = new DateOnly(2026, 3, 31) }, CancellationToken.None);

    private DetectBezugsteuerCommandHandler Handler() =>
        new(_world.SupplierInvoices, _lines, _journals, _journalLines, _contacts, _world.Entries, _world.ConfigProvider, _world.UnitOfWork.Object);
}
