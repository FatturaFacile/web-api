// <copyright file="PaymentImportValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.PaymentImports;

public sealed class PaymentImportValidatorsTests
{
    private readonly ImportPaymentsCommandValidator _import = new();

    [Theory]
    [InlineData("statement.xml")]
    [InlineData("STATEMENT.TXT")]
    public void Import_AcceptsAnXmlOrTxtFile(string name) =>
        Assert.True(_import.Validate(new ImportPaymentsCommand(name, "<a/>")).IsValid);

    [Fact]
    public void Import_RequiresTheContent()
    {
        var error = Assert.Single(_import.Validate(new ImportPaymentsCommand("a.xml", null)).Errors);

        Assert.Equal("file", error.PropertyName);
    }

    [Fact]
    public void Import_RefusesAFileOverTenMegabytes()
    {
        var content = new string('a', ImportPaymentsCommandValidator.MaxBytes + 1);

        Assert.Equal("file", Assert.Single(_import.Validate(new ImportPaymentsCommand("a.xml", content)).Errors).PropertyName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("statement.pdf")]
    public void Import_RefusesAMissingOrUnsupportedFileName(string? name) =>
        Assert.Equal("file", Assert.Single(_import.Validate(new ImportPaymentsCommand(name, "<a/>")).Errors).PropertyName);

    [Fact]
    public void Import_RefusesATooLongFileName() =>
        Assert.Equal("file", Assert.Single(_import.Validate(new ImportPaymentsCommand(new string('n', 252) + ".xml", "<a/>")).Errors).PropertyName);

    [Fact]
    public async Task Match_RequiresAnExistingInvoice()
    {
        var invoices = new PaymentImportsHarness().Invoices;
        var existing = invoices.AddInvoice();
        var validator = new MatchPaymentImportLineCommandValidator(invoices.Invoices);

        Assert.True((await validator.ValidateAsync(Command(existing.Id))).IsValid);
        Assert.Equal("invoice_id", Assert.Single((await validator.ValidateAsync(Command(Guid.NewGuid()))).Errors).PropertyName);
        Assert.Equal("invoice_id", Assert.Single((await validator.ValidateAsync(new MatchPaymentImportLineCommand(Guid.NewGuid(), Guid.NewGuid()))).Errors).PropertyName);
    }

    [Fact]
    public void Match_RequiresTheRepository() =>
        Assert.Throws<ArgumentNullException>(() => new MatchPaymentImportLineCommandValidator(null!));

    private static MatchPaymentImportLineCommand Command(Guid invoice) =>
        new(Guid.NewGuid(), Guid.NewGuid()) { InvoiceId = new Optional<Guid?>(invoice) };
}
