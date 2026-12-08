// <copyright file="CreateInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="CreateInvoiceCommand"/> with the rules of Laravel "StoreInvoiceRequest".
/// </summary>
public sealed class CreateInvoiceCommandValidator : OptionalFieldValidator<CreateInvoiceCommand>
{
    private const int CurrencyLength = 3;
    private const decimal MinimumExchangeRate = 0.000001m;

    private static readonly IReadOnlyList<string> Jurisdictions = [Invoice.JurisdictionItaly, Invoice.JurisdictionSwitzerland];

    private readonly IRepository<Contact> _contacts;
    private readonly IRepository<Invoice> _invoices;
    private readonly IRepository<PaymentTerm> _paymentTerms;
    private readonly IRepository<FreeTradeAgreement> _agreements;
    private readonly IProductLookup _products;
    private readonly IRepository<DeclarationOfIntent> _declarations;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateInvoiceCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="invoices">The invoice repository.</param>
    /// <param name="paymentTerms">The payment term repository.</param>
    /// <param name="agreements">The free trade agreement repository.</param>
    /// <param name="products">The product lookup.</param>
    /// <param name="declarations">The declaration of intent repository.</param>
    public CreateInvoiceCommandValidator(
        IRepository<Contact> contacts,
        IRepository<Invoice> invoices,
        IRepository<PaymentTerm> paymentTerms,
        IRepository<FreeTradeAgreement> agreements,
        IProductLookup products,
        IRepository<DeclarationOfIntent> declarations)
    {
        _contacts = contacts;
        _invoices = invoices;
        _paymentTerms = paymentTerms;
        _agreements = agreements;
        _products = products;
        _declarations = declarations;

        AddReferenceRules();
        AddHeaderRules();
        AddTradeRules();
        AddItemRules();
    }

    /// <summary>
    /// Gets the print languages a document can be frozen in.
    /// </summary>
    public static IReadOnlyList<string> Locales { get; } = ["it-CH", "de-CH", "fr-CH", "it-IT", "en"];

    private static string Required(string field) => $"The {Label(field)} field is required.";

    private void AddReferenceRules()
    {
        _ = RuleFor(c => c.ContactId.Value).NotNull().WithMessage(Required("contact_id")).OverridePropertyName("contact_id");
        _ = When(c => c.ContactId.Value is not null, () =>
            RuleFor(c => c.ContactId.Value)
                .MustAsync((id, cancellationToken) => _contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id"));
        _ = When(c => c.RelatedInvoiceId.Value is not null, () =>
            RuleFor(c => c.RelatedInvoiceId.Value)
                .MustAsync((id, cancellationToken) => _invoices.AnyAsync(invoice => invoice.Id == id, cancellationToken))
                .WithMessage("The selected related invoice id is invalid.")
                .OverridePropertyName("related_invoice_id"));
        _ = When(c => c.PaymentTermId.Value is not null, () =>
            RuleFor(c => c.PaymentTermId.Value)
                .MustAsync((id, cancellationToken) => _paymentTerms.AnyAsync(term => term.Id == id, cancellationToken))
                .WithMessage("The selected payment term id is invalid.")
                .OverridePropertyName("payment_term_id"));
        _ = When(c => c.DeclarationOfIntentId.Value is not null, () =>
            RuleFor(c => c.DeclarationOfIntentId.Value)
                .MustAsync((id, cancellationToken) => _declarations.AnyAsync(declaration => declaration.Id == id, cancellationToken))
                .WithMessage("The selected declaration of intent id is invalid.")
                .OverridePropertyName("declaration_of_intent_id"));
        _ = When(c => c.FreeTradeAgreementId.Value is not null, () =>
            RuleFor(c => c.FreeTradeAgreementId.Value)
                .MustAsync((id, cancellationToken) => _agreements.AnyAsync(agreement => agreement.Id == id, cancellationToken))
                .WithMessage("The selected free trade agreement id is invalid.")
                .OverridePropertyName("free_trade_agreement_id"));
    }

    private void AddHeaderRules()
    {
        _ = RuleFor(c => c.InvoiceType.Value).NotNull().WithMessage(Required("invoice_type")).OverridePropertyName("invoice_type");
        Choice(c => c.InvoiceType, "invoice_type", InvoiceTypes.All);
        _ = RuleFor(c => c.Date.Value).NotNull().WithMessage(Required("date")).OverridePropertyName("date");
        _ = RuleFor(c => c.DueDate.Value)
            .Must((command, dueDate) => command.Date.Value is not { } date || dueDate >= date)
            .WithMessage("The due date field must be a date after or equal to date.")
            .When(c => c.DueDate.Value is not null)
            .OverridePropertyName("due_date");
        _ = RuleFor(c => c.Currency.Value).NotEmpty().WithMessage(Required("currency")).OverridePropertyName("currency");
        _ = RuleFor(c => c.Currency.Value)
            .Length(CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .When(c => !string.IsNullOrEmpty(c.Currency.Value))
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.ExchangeRate.Value)
            .Must(rate => rate >= MinimumExchangeRate)
            .WithMessage("The exchange rate field must be at least 0.000001.")
            .When(c => c.ExchangeRate.Value is not null)
            .OverridePropertyName("exchange_rate");
        _ = RuleFor(c => c.Jurisdiction.Value).NotNull().WithMessage(Required("jurisdiction")).OverridePropertyName("jurisdiction");
        Choice(c => c.Jurisdiction, "jurisdiction", Jurisdictions);
        Choice(c => c.Locale, "locale", Locales);
        Choice(c => c.EnasarcoAgentType, "enasarco_agent_type", EnasarcoAgentTypes.All);
        Choice(c => c.VatNature, "vat_nature", VatNatures.Issuable);
        Text(c => c.Notes, "notes", Invoice.NotesMaxLength);
    }

    private void AddTradeRules()
    {
        Text(c => c.OriginDeclarationText, "origin_declaration_text", Invoice.NotesMaxLength);
        Text(c => c.IncotermPlace, "incoterm_place", Invoice.IncotermPlaceMaxLength);
        _ = RuleFor(c => c.Incoterm.Value)
            .Must(Incoterms.IsValid)
            .WithMessage("The selected incoterm is invalid.")
            .When(c => c.Incoterm.Value is not null)
            .OverridePropertyName("incoterm");
        AtLeast(c => c.FreightAmount, "freight_amount", 0m);
        AtLeast(c => c.InsuranceAmount, "insurance_amount", 0m);
    }

    private void AddItemRules()
    {
        _ = RuleFor(c => c.Items.Value).NotNull().WithMessage(Required("items")).OverridePropertyName("items");
        _ = RuleFor(c => c.Items.Value)
            .Must(items => items!.Count > 0)
            .WithMessage("The items field must have at least 1 items.")
            .When(c => c.Items.Value is not null)
            .OverridePropertyName("items");
        _ = When(c => c.Items.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Items.Value).CustomAsync((items, context, cancellationToken) =>
                InvoiceLineChecks.ValidateAsync(items!, context, _products, cancellationToken)));
    }
}
