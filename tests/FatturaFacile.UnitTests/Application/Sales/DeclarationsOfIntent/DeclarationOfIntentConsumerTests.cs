// <copyright file="DeclarationOfIntentConsumerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.DeclarationsOfIntent;

public sealed class DeclarationOfIntentConsumerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Consume_TakesTheNetTotalFromTheCeiling()
    {
        var invoice = NewInvoice(net: 400m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        invoice.LinkDeclaration(declaration.Id);

        await _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None);

        Assert.Equal((400m, 600m), (declaration.ConsumedAmount, declaration.ResidualAmount));
    }

    [Fact]
    public async Task Consume_TheWholeResidualIsAllowed()
    {
        var invoice = NewInvoice(net: 1000m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        invoice.LinkDeclaration(declaration.Id);

        await _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None);

        Assert.Equal(0m, declaration.ResidualAmount);
    }

    [Fact]
    public async Task Consume_AnInvoiceWithoutNetTotalConsumesNothing()
    {
        var invoice = NewInvoice(net: 0m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        invoice.LinkDeclaration(declaration.Id);

        await _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None);

        Assert.Equal(0m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Consume_WithoutADeclarationNothingHappens()
    {
        var invoice = NewInvoice(net: 400m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);

        await _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None);

        Assert.Equal(0m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Consume_AnUnknownDeclarationIsRefused()
    {
        var invoice = NewInvoice(net: 400m);
        invoice.LinkDeclaration(Guid.NewGuid());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None));

        Assert.Equal(["The declaration of intent does not belong to this customer."], error.Errors[DeclarationOfIntentConsumer.DeclarationField]);
    }

    [Fact]
    public async Task Consume_TheDeclarationOfAnotherCustomerIsRefused()
    {
        var invoice = NewInvoice(net: 400m);
        var declaration = _invoices.AddDeclaration(Guid.NewGuid());
        invoice.LinkDeclaration(declaration.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None));

        Assert.Contains(DeclarationOfIntentConsumer.DeclarationField, error.Errors.Keys);
        Assert.Equal(0m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Consume_ADeclarationThatWeIssuedIsRefused()
    {
        var invoice = NewInvoice(net: 400m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId, direction: DeclarationDirections.Issued);
        invoice.LinkDeclaration(declaration.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None));

        Assert.Contains(DeclarationOfIntentConsumer.DeclarationField, error.Errors.Keys);
    }

    [Fact]
    public async Task Consume_ARevokedDeclarationIsRefused()
    {
        var invoice = NewInvoice(net: 400m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        declaration.Revoke(new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), "withdrawn");
        invoice.LinkDeclaration(declaration.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None));

        Assert.Equal(["Declaration of intent 12345678901234567-000001 was revoked on 2026-05-01."], error.Errors[DeclarationOfIntentConsumer.DeclarationField]);
    }

    [Fact]
    public async Task Consume_ADateOutsideTheValidityIsRefused()
    {
        var invoice = NewInvoice(net: 400m, date: new DateOnly(2027, 1, 2));
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        invoice.LinkDeclaration(declaration.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None));

        Assert.Equal(["Declaration of intent 12345678901234567-000001 does not cover the date of the document."], error.Errors[DeclarationOfIntentConsumer.DeclarationField]);
    }

    [Fact]
    public async Task Consume_BeyondThePlafondIsRefusedAndTellsWhatIsLeft()
    {
        var invoice = NewInvoice(net: 700m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        declaration.Consume(400m);
        invoice.LinkDeclaration(declaration.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Declarations.ConsumeAsync(invoice, CancellationToken.None));

        Assert.Equal(["The document exceeds the plafond of declaration of intent 12345678901234567-000001: 600.00 left."], error.Errors[DeclarationOfIntentConsumer.DeclarationField]);
        Assert.Equal(400m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Release_GivesBackTheNetTotalOfTheCreditNote()
    {
        var original = NewInvoice(net: 500m);
        var declaration = _invoices.AddDeclaration(original.ContactId);
        declaration.Consume(500m);
        original.LinkDeclaration(declaration.Id);
        var creditNote = NewInvoice(net: 200m, type: InvoiceTypes.CreditNote);

        await _invoices.Declarations.ReleaseAsync(creditNote, original, CancellationToken.None);

        Assert.Equal(300m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Release_AnOriginalWithoutADeclarationDoesNothing()
    {
        var original = NewInvoice(net: 500m);
        var declaration = _invoices.AddDeclaration(original.ContactId);
        declaration.Consume(500m);

        await _invoices.Declarations.ReleaseAsync(NewInvoice(net: 200m, type: InvoiceTypes.CreditNote), original, CancellationToken.None);

        Assert.Equal(500m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Release_ADeletedDeclarationDoesNothing()
    {
        var original = NewInvoice(net: 500m);
        original.LinkDeclaration(Guid.NewGuid());

        await _invoices.Declarations.ReleaseAsync(NewInvoice(net: 200m, type: InvoiceTypes.CreditNote), original, CancellationToken.None);

        Assert.Empty(_invoices.DeclarationRepository.Items);
    }

    [Fact]
    public async Task NullArguments_Throw()
    {
        var invoice = NewInvoice(net: 1m);

        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Declarations.ConsumeAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Declarations.ReleaseAsync(null!, invoice, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Declarations.ReleaseAsync(invoice, null!, CancellationToken.None));
    }

    private static Invoice NewInvoice(decimal net, DateOnly? date = null, string type = InvoiceTypes.Standard)
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", type, date ?? SalesFixtures.Today, "EUR");
        invoice.SetTotals(net, 0m, net, 0m, net);
        return invoice;
    }
}
