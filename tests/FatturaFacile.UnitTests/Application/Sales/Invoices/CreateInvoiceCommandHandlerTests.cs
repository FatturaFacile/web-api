// <copyright file="CreateInvoiceCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class CreateInvoiceCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Create_IssuesAndSavesTheInvoiceWithTheDefaultsOfTheContact()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        contact.SetDocumentLanguage("de");
        contact.SetInvoicing(null, null, "EXW");

        var dto = await _invoices.CreateHandler().Handle(Valid(contact.Id), CancellationToken.None);

        var invoice = Assert.Single(_invoices.Invoices.Added);
        Assert.Equal(invoice.Id, dto.Id);
        _invoices.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.InvoiceDrafted, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.InvoicePosted, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal("INV-2026-0001", dto.InvoiceNumber);
        Assert.Equal(InvoiceStatuses.Posted, dto.Status);
        Assert.Equal(("de", "EXW", "IT"), (dto.Locale, dto.Incoterm, dto.Jurisdiction));
        Assert.Equal((false, false), (dto.SplitPayment, dto.ReverseCharge));
        Assert.Equal(1m, dto.ExchangeRate);
        Assert.Equal("Acme", dto.Contact!.Name);
        Assert.Single(dto.Items!);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_AppliesEveryFieldOfTheRequest()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var agreement = Guid.NewGuid();
        var term = Guid.NewGuid();
        var related = Guid.NewGuid();
        var command = Valid(contact.Id) with
        {
            InvoiceType = Set<string?>(InvoiceTypes.Proforma),
            Jurisdiction = Set<string?>("CH"),
            SplitPayment = Set<bool?>(true),
            ReverseCharge = Set<bool?>(true),
            DueDate = Set<DateOnly?>(new DateOnly(2026, 8, 1)),
            Notes = Set<string?>("note"),
            Locale = Set<string?>("fr-CH"),
            PaymentTermId = Set<Guid?>(term),
            RelatedInvoiceId = Set<Guid?>(related),
            ExchangeRate = Set<decimal?>(0.95m),
            Incoterm = Set<string?>("DAP"),
            IncotermPlace = Set<string?>("Zurich"),
            FreightAmount = Set<decimal?>(12.5m),
            InsuranceAmount = Set<decimal?>(3m),
            FreeTradeAgreementId = Set<Guid?>(agreement),
            OriginDeclarationText = Set<string?>("origin"),
            DutyExemptionEligible = Set<bool?>(true),
        };

        var dto = await _invoices.CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(InvoiceStatuses.Draft, dto.Status);
        _invoices.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.InvoicePosted, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Equal("PRO-2026-0001", dto.InvoiceNumber);
        Assert.Equal(("CH", true, true), (dto.Jurisdiction, dto.SplitPayment, dto.ReverseCharge));
        Assert.Equal((new DateOnly(2026, 8, 1), "note", "fr-CH", term, related), (dto.DueDate, dto.Notes, dto.Locale, dto.PaymentTermId, dto.RelatedInvoiceId));
        Assert.Equal((0.95m, InvoiceExchangeRateSources.Document), (dto.ExchangeRate, dto.ExchangeRateSource));
        Assert.Equal(("DAP", "Zurich", 12.5m, 3m), (dto.Incoterm, dto.IncotermPlace, dto.FreightAmount, dto.InsuranceAmount));
        Assert.Equal((agreement, "origin", true), (dto.FreeTradeAgreementId, dto.OriginDeclarationText, dto.DutyExemptionEligible));
    }

    [Fact]
    public async Task Create_WithADeclarationOfIntentLinksItAndTakesTheNetTotalFromItsCeiling()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var declaration = _invoices.AddDeclaration(contact.Id);

        var dto = await _invoices.CreateHandler().Handle(Valid(contact.Id) with { DeclarationOfIntentId = Set<Guid?>(declaration.Id) }, CancellationToken.None);

        Assert.Equal(declaration.Id, dto.DeclarationOfIntentId);
        Assert.Equal(100m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Create_AProformaWithADeclarationDoesNotConsumeIt()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var declaration = _invoices.AddDeclaration(contact.Id);

        var dto = await _invoices.CreateHandler().Handle(
            Valid(contact.Id) with { InvoiceType = Set<string?>(InvoiceTypes.Proforma), DeclarationOfIntentId = Set<Guid?>(declaration.Id) },
            CancellationToken.None);

        Assert.Equal(declaration.Id, dto.DeclarationOfIntentId);
        Assert.Equal(0m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Create_WithTheDeclarationOfAnotherCustomerIsRefused()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var declaration = _invoices.AddDeclaration(Guid.NewGuid());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _invoices.CreateHandler().Handle(Valid(contact.Id) with { DeclarationOfIntentId = Set<Guid?>(declaration.Id) }, CancellationToken.None));

        Assert.Contains("declaration_of_intent_id", error.Errors.Keys);
        Assert.Empty(_invoices.Invoices.Added);
        Assert.Equal(0m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Create_AForeignCurrencyWithAStatedRateNeedsNoServiceRate()
    {
        var contact = _invoices.Sales.AddContact("Acme");

        var dto = await _invoices.CreateHandler().Handle(
            Valid(contact.Id) with { Currency = Set<string?>("CHF"), ExchangeRate = Set<decimal?>(0.95m) },
            CancellationToken.None);

        Assert.Equal(("CHF", 0.95m, InvoiceExchangeRateSources.Document), (dto.Currency, dto.ExchangeRate, dto.ExchangeRateSource));
    }

    [Fact]
    public async Task Create_AForeignCurrencyWithoutARateIsRefused()
    {
        var contact = _invoices.Sales.AddContact("Acme");

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            _invoices.CreateHandler().Handle(Valid(contact.Id) with { Currency = Set<string?>("CHF") }, CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Empty(_invoices.Invoices.Added);
    }

    [Fact]
    public async Task Create_UnknownContact_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _invoices.CreateHandler().Handle(Valid(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Create_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.CreateHandler().Handle(null!, CancellationToken.None));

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
}
