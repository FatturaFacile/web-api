// <copyright file="CreateSelfInvoiceCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class CreateSelfInvoiceCommandHandlerTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    private readonly PassiveInvoicesHarness _purchases = new();
    private readonly InvoiceHarness _invoices = new();
    private readonly CreateSelfInvoiceCommandValidator _validator = new();

    [Fact]
    public async Task Create_IssuesTheSelfInvoiceOnItsOwnSeriesFromTheNetOfTheReceivedDocument()
    {
        var supplier = _invoices.Sales.AddContact("Fornitore");
        var source = _purchases.AddInvoice(supplier.Id, "F-1");

        var dto = await Handler().Handle(new CreateSelfInvoiceCommand(source.Id, "TD17", Day, 22m, null, null, "note"), CancellationToken.None);

        Assert.Equal(("TD17", source.Id, null), (dto.DocumentType, dto.SourcePassiveInvoiceId, dto.VatNature));
        Assert.Equal("EUR", dto.Currency);
        Assert.Equal(0m, dto.ReceivableAmount);
        var item = Assert.Single(dto.Items!);
        Assert.Equal("Integrazione/autofattura per acquisto servizi dall'estero F-1", item.Description);
        Assert.Equal(100m, item.UnitPrice);
        Assert.Equal(22m, item.TaxRate);
        _invoices.Sales.Sequence.Verify(s => s.NextAsync(FiscalDocumentTypes.SelfInvoiceSeries, 2026, It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_UsesTheGivenDescriptionVatNatureAndTheRateOfTheReceivedDocument()
    {
        var supplier = _invoices.Sales.AddContact("Fornitore");
        var source = _purchases.AddInvoice(supplier.Id, "F-1");
        source.SetTerms(null, 1.1m);

        var dto = await Handler().Handle(new CreateSelfInvoiceCommand(source.Id, "TD21", Day, 0m, "N4", "Custom", null), CancellationToken.None);

        Assert.Equal("N4", dto.VatNature);
        Assert.Equal("Custom", Assert.Single(dto.Items!).Description);
        Assert.Equal(1.1m, dto.ExchangeRate);
    }

    [Fact]
    public async Task Create_ABlankVatNatureIsIgnored()
    {
        var source = _purchases.AddInvoice(_invoices.Sales.AddContact("Fornitore").Id);

        var dto = await Handler().Handle(new CreateSelfInvoiceCommand(source.Id, "TD16", Day, 22m, "  ", null, null), CancellationToken.None);

        Assert.Null(dto.VatNature);
    }

    [Fact]
    public async Task Create_RefusesATypeThatCannotStartFromAReceivedInvoice()
    {
        var source = _purchases.AddInvoice();

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new CreateSelfInvoiceCommand(source.Id, "TD01", Day, 22m, null, null, null), CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("document_type"));
        Assert.Empty(_invoices.Invoices.Added);
    }

    [Fact]
    public async Task Create_RefusesASecondDocumentOfTheSameTypeForTheSameReceivedInvoice()
    {
        var source = _purchases.AddInvoice(_invoices.Sales.AddContact("Fornitore").Id);
        var command = new CreateSelfInvoiceCommand(source.Id, "TD17", Day, 22m, null, null, null);
        _ = await Handler().Handle(command, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(command, CancellationToken.None));

        Assert.Contains("already exists", Assert.Single(exception.Errors["document_type"]), StringComparison.Ordinal);
        _ = Assert.Single(_invoices.Invoices.Added);
    }

    [Fact]
    public async Task Create_AllowsADifferentTypeForTheSameReceivedInvoice()
    {
        var source = _purchases.AddInvoice(_invoices.Sales.AddContact("Fornitore").Id);
        _ = await Handler().Handle(new CreateSelfInvoiceCommand(source.Id, "TD17", Day, 22m, null, null, null), CancellationToken.None);

        var second = await Handler().Handle(new CreateSelfInvoiceCommand(source.Id, "TD19", Day, 22m, null, null, null), CancellationToken.None);

        Assert.Equal("TD19", second.DocumentType);
    }

    [Fact]
    public async Task Create_UnknownReceivedInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new CreateSelfInvoiceCommand(Guid.NewGuid(), "TD17", Day, 22m, null, null, null), CancellationToken.None));

    [Fact]
    public async Task Create_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Validator_AcceptsAValidRequest()
    {
        Assert.True(_validator.Validate(new CreateSelfInvoiceCommand(Guid.Empty, "TD17", Day, 22m, null, "d", "n")).IsValid);
        Assert.True(_validator.Validate(new CreateSelfInvoiceCommand(Guid.Empty, "TD28", Day, 0m, "N4", null, null)).IsValid);
    }

    [Fact]
    public void Validator_RequiresTheTypeTheDateAndTheRate()
    {
        var result = _validator.Validate(new CreateSelfInvoiceCommand(Guid.Empty, null, null, null, null, null, null));

        Assert.Equal(["date", "document_type", "tax_rate"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("TD99", 22, "document_type")]
    [InlineData("TD17", -1, "tax_rate")]
    [InlineData("TD17", 101, "tax_rate")]
    public void Validator_RefusesAnUnknownTypeAndARateOutOfRange(string type, int rate, string field) =>
        Assert.Equal(field, Assert.Single(_validator.Validate(new CreateSelfInvoiceCommand(Guid.Empty, type, Day, rate, null, null, null)).Errors).PropertyName);

    [Fact]
    public void Validator_RequiresAVatNatureForAZeroRateAndRefusesARetiredOne()
    {
        var missing = _validator.Validate(new CreateSelfInvoiceCommand(Guid.Empty, "TD17", Day, 0m, null, null, null));
        var retired = _validator.Validate(new CreateSelfInvoiceCommand(Guid.Empty, "TD17", Day, 22m, "N2", null, null));

        Assert.Equal("vat_nature", Assert.Single(missing.Errors).PropertyName);
        Assert.Equal("vat_nature", Assert.Single(retired.Errors).PropertyName);
    }

    [Fact]
    public void Validator_BoundsTheDescriptionAndTheNotes()
    {
        var result = _validator.Validate(new CreateSelfInvoiceCommand(Guid.Empty, "TD17", Day, 22m, null, new string('d', 1001), new string('n', 2001)));

        Assert.Equal(["Description", "Notes"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    private CreateSelfInvoiceCommandHandler Handler() =>
        new(_purchases.Invoices, _invoices.Invoices, _invoices.Issuer, _invoices.Assembler, _invoices.Sales.UnitOfWork.Object);
}
