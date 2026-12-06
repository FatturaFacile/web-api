// <copyright file="CreateInvoiceCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class CreateInvoiceCommandValidatorTests
{
    private readonly InvoiceHarness _invoices = new();
    private readonly InMemoryRepository<PaymentTerm> _terms = new();
    private readonly InMemoryRepository<FreeTradeAgreement> _agreements = new();

    [Fact]
    public async Task AMinimalCommand_IsValid()
    {
        var contact = _invoices.Sales.AddContact("Acme");

        var result = await Validate(Valid(contact.Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AnEmptyCommand_ReportsTheRequiredFields()
    {
        var result = await Validate(new CreateInvoiceCommand());

        Assert.Equal(["contact_id", "currency", "date", "invoice_type", "items", "jurisdiction"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The contact id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ExistingReferences_AreAccepted()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var related = _invoices.AddInvoice();
        var term = new PaymentTerm("NET30", "Net 30");
        var agreement = new FreeTradeAgreement("EFTA");
        _terms.Items.Add(term);
        _agreements.Items.Add(agreement);

        var result = await Validate(Valid(contact.Id) with
        {
            RelatedInvoiceId = Set<Guid?>(related.Id),
            PaymentTermId = Set<Guid?>(term.Id),
            FreeTradeAgreementId = Set<Guid?>(agreement.Id),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UnknownReferencesAndInvalidValues_AreReported()
    {
        var date = SalesFixtures.Today;
        var command = new CreateInvoiceCommand
        {
            ContactId = Set<Guid?>(Guid.NewGuid()),
            RelatedInvoiceId = Set<Guid?>(Guid.NewGuid()),
            PaymentTermId = Set<Guid?>(Guid.NewGuid()),
            FreeTradeAgreementId = Set<Guid?>(Guid.NewGuid()),
            InvoiceType = Set<string?>("other"),
            Date = Set<DateOnly?>(date),
            DueDate = Set<DateOnly?>(date.AddDays(-1)),
            Currency = Set<string?>("EU"),
            ExchangeRate = Set<decimal?>(0m),
            Jurisdiction = Set<string?>("DE"),
            Locale = Set<string?>("xx"),
            Notes = Set<string?>(new string('n', Invoice.NotesMaxLength + 1)),
            OriginDeclarationText = Set<string?>(new string('o', Invoice.NotesMaxLength + 1)),
            IncotermPlace = Set<string?>(new string('p', Invoice.IncotermPlaceMaxLength + 1)),
            Incoterm = Set<string?>("ZZZ"),
            FreightAmount = Set<decimal?>(-1m),
            InsuranceAmount = Set<decimal?>(-1m),
            Items = Set<IReadOnlyList<InvoiceLineInput>?>([]),
        };

        var result = await Validate(command);

        Assert.Equal(
            [
                "contact_id",
                "currency",
                "due_date",
                "exchange_rate",
                "free_trade_agreement_id",
                "freight_amount",
                "incoterm",
                "incoterm_place",
                "insurance_amount",
                "invoice_type",
                "items",
                "jurisdiction",
                "locale",
                "notes",
                "origin_declaration_text",
                "payment_term_id",
                "related_invoice_id",
            ],
            Fields(result));
    }

    [Fact]
    public async Task AnExistingDeclarationOfIntent_IsAccepted()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var declaration = _invoices.AddDeclaration(contact.Id);

        var result = await Validate(Valid(contact.Id) with { DeclarationOfIntentId = Set<Guid?>(declaration.Id) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AnUnknownDeclarationOfIntent_IsReported()
    {
        var contact = _invoices.Sales.AddContact("Acme");

        var result = await Validate(Valid(contact.Id) with { DeclarationOfIntentId = Set<Guid?>(Guid.NewGuid()) });

        var error = result.Errors.Single();
        Assert.Equal(("declaration_of_intent_id", "The selected declaration of intent id is invalid."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task ANullDeclarationOfIntent_IsNotChecked()
    {
        var contact = _invoices.Sales.AddContact("Acme");

        var result = await Validate(Valid(contact.Id) with { DeclarationOfIntentId = Set<Guid?>(null) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task TheDueDate_MayEqualTheDateAndIsNotComparedWithoutADate()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var equal = await Validate(Valid(contact.Id) with { DueDate = Set<DateOnly?>(SalesFixtures.Today), ExchangeRate = Set<decimal?>(0.000001m) });
        var withoutDate = await Validate(new CreateInvoiceCommand { DueDate = Set<DateOnly?>(SalesFixtures.Today) });

        Assert.True(equal.IsValid);
        Assert.DoesNotContain("due_date", Fields(withoutDate));
    }

    [Fact]
    public async Task TheLines_AreCheckedOneByOne()
    {
        var contact = _invoices.Sales.AddContact("Acme");

        var result = await Validate(Valid(contact.Id) with
        {
            Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line(), InvoiceHarness.Line(quantity: 0m)]),
        });

        Assert.Equal(["items.1.quantity"], Fields(result));
    }

    [Fact]
    public void TheLocales_AreTheSupportedOnes() =>
        Assert.Equal(["it-CH", "de-CH", "fr-CH", "it-IT", "en"], CreateInvoiceCommandValidator.Locales);

    private static CreateInvoiceCommand Valid(Guid contact) => new()
    {
        ContactId = Set<Guid?>(contact),
        InvoiceType = Set<string?>(InvoiceTypes.Standard),
        Date = Set<DateOnly?>(SalesFixtures.Today),
        Currency = Set<string?>("EUR"),
        Jurisdiction = Set<string?>("IT"),
        Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line()]),
    };

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<ValidationResult> Validate(CreateInvoiceCommand command) =>
        new CreateInvoiceCommandValidator(_invoices.Sales.Contacts, _invoices.Invoices, _terms, _agreements, _invoices.Sales.Products.Object, _invoices.DeclarationRepository).ValidateAsync(command);
}
