// <copyright file="AiCopilotHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Accounting;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Copilot;
using FatturaFacile.Application.AiCognitive.Insights;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The accounting copilot, the knowledge index, the drafts and the predictive insights over the in-memory stores of
/// <see cref="AiCognitiveHarness"/>.
/// </summary>
public sealed class AiCopilotHarness
{
    public AiCopilotHarness(string country = "CH")
    {
        Company = new Tenant("Acme", "Acme SA", country, "CHF");
        Base.Tenant.SetupGet(t => t.TenantId).Returns(Company.Id);
        Tenants = new InMemoryRepository<Tenant>(Company);
        Catalogue = new CodingCatalogue(Accounts, VatCodes, CostCenters, Base.Query);
        Coding = new CodingService(Tenants, Base.Tenant.Object, Catalogue, Base.Policy, Base.Gateway, Base.Service);
        Reconciliation = new ReconciliationService(Base.Lines, Base.Invoices, Base.Contacts, Base.Query, Base.Service);
        Source = new KnowledgeDocumentSource(Base.Contacts, Base.Invoices, Quotes, Base.Query);
        Index = new VectorIndexService(Embeddings, Source, Embedder, Base.Query, Base.UnitOfWork.Object);
        Translator = new SafeQueryTranslator(Base.Gateway, Governed.Object, Base.User.Object, Base.Clock.Object);
        Drafts = new DraftGenerationService(Base.Gateway);
        Insights = new PredictiveInsightsService(Signals.Object, Base.Service, Base.Invoices, Base.Query, Base.Clock.Object);
        Guard = new AnomalyGuardService(Base.Service, PassiveInvoices, Base.Invoices, InvoiceItems, Base.Contacts, Base.Query, Base.Clock.Object);
        Signals.Setup(s => s.CashFlowAsync(It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync((CashFlowProjection?)null);
        Signals.Setup(s => s.PaymentBehavioursAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);
        Signals.Setup(s => s.ReorderCandidatesAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);
    }

    public static DateOnly Today => DateOnly.FromDateTime(AiCognitiveHarness.Now);

    public AiCognitiveHarness Base { get; } = new();

    public Tenant Company { get; }

    public LocalHashEmbedder Embedder { get; } = new();

    public Mock<IGovernedQueryExecutor> Governed { get; } = new();

    public Mock<IPredictiveSignals> Signals { get; } = new();

    public InMemoryRepository<Tenant> Tenants { get; }

    public InMemoryRepository<LedgerAccount> Accounts { get; } = new();

    public InMemoryRepository<LedgerVatCode> VatCodes { get; } = new();

    public InMemoryRepository<CostCenter> CostCenters { get; } = new();

    public InMemoryRepository<AiEmbedding> Embeddings { get; } = new();

    public InMemoryRepository<Quote> Quotes { get; } = new();

    public InMemoryRepository<PassiveInvoice> PassiveInvoices { get; } = new();

    public InMemoryRepository<InvoiceItem> InvoiceItems { get; } = new();

    public CodingCatalogue Catalogue { get; }

    public CodingService Coding { get; }

    public ReconciliationService Reconciliation { get; }

    public KnowledgeDocumentSource Source { get; }

    public VectorIndexService Index { get; }

    public SafeQueryTranslator Translator { get; }

    public DraftGenerationService Drafts { get; }

    public PredictiveInsightsService Insights { get; }

    public AnomalyGuardService Guard { get; }

    public LedgerAccount AddAccount(string code, string name, string type = LedgerAccountTypes.Expense)
    {
        var account = new LedgerAccount(code, name, type, NormalBalances.Debit);
        Accounts.Items.Add(account);
        return account;
    }

    public LedgerVatCode AddVatCode(string code, decimal rate, string country = "CH")
    {
        var vat = new LedgerVatCode(code, description: null, country, rate);
        VatCodes.Items.Add(vat);
        return vat;
    }

    public CostCenter AddCostCenter(string code, string name)
    {
        var center = new CostCenter(code, name);
        CostCenters.Items.Add(center);
        return center;
    }

    public BankStatementLine AddLine(decimal amount, string description, string? reference = null, string direction = BankingVocabulary.Credit, DateOnly? booked = null, string currency = "CHF")
    {
        var line = new BankStatementLine(Guid.NewGuid(), Base.Lines.Items.Count + 1, booked ?? Today, direction, amount, currency, new string('a', 63) + Base.Lines.Items.Count.ToString(System.Globalization.CultureInfo.InvariantCulture));
        line.SetDetails(reference, qrReference: null, description, counterpartName: null, counterpartIban: null, entryReference: null, feeAmount: 0m);
        Base.Lines.Items.Add(line);
        return line;
    }

    public Invoice AddInvoice(Contact contact, string number, decimal gross, DateOnly? date = null, string currency = "CHF", Action<Invoice>? configure = null)
    {
        var invoice = new Invoice(contact.Id, number, InvoiceTypes.Standard, date ?? Today, currency);
        invoice.AssignTenant(Company.Id);
        invoice.SetTotals(gross, 0m, gross, 0m, gross);
        configure?.Invoke(invoice);
        Base.Invoices.Items.Add(invoice);
        return invoice;
    }

    public PassiveInvoice AddPassive(Guid supplierId, string number, decimal total, DateOnly? date = null, string? qr = null, string? xml = null)
    {
        var invoice = new PassiveInvoice(supplierId, number, date ?? Today);
        invoice.SetAmounts(total, total, 0m, 0m, 0m, 0m);
        invoice.SetSource(documentHash: null, sdiFileName: null, xml, qr);
        invoice.AssignTenant(Company.Id);
        PassiveInvoices.Items.Add(invoice);
        return invoice;
    }

    public Contact AddSupplier(string? iban)
    {
        var supplier = Base.AddContact(company: "Supplier SA");
        supplier.ChangeType(ContactTypes.Supplier);
        supplier.SetBanking(iban, qrIban: null);
        return supplier;
    }
}
