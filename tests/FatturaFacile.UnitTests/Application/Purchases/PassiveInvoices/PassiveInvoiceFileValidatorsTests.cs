// <copyright file="PassiveInvoiceFileValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class PassiveInvoiceFileValidatorsTests
{
    private readonly ReceivePassiveInvoiceCommandValidator _receive = new();
    private readonly ImportSdiPassiveInvoiceCommandValidator _import = new();

    [Theory]
    [InlineData("invoice.xml")]
    [InlineData("INVOICE.P7M")]
    [InlineData("invoice.txt")]
    public void Receive_AcceptsAnXmlP7mOrTxtFile(string name) =>
        Assert.True(_receive.Validate(new ReceivePassiveInvoiceCommand(name, "<a/>")).IsValid);

    [Theory]
    [InlineData("invoice.xml")]
    [InlineData("INVOICE.TXT")]
    public void Import_AcceptsAnXmlOrTxtFile(string name) =>
        Assert.True(_import.Validate(new ImportSdiPassiveInvoiceCommand(name, "<a/>")).IsValid);

    [Fact]
    public void Import_RefusesAP7mFile()
    {
        var error = Assert.Single(_import.Validate(new ImportSdiPassiveInvoiceCommand("invoice.p7m", "<a/>")).Errors);

        Assert.Equal("xml_file", error.PropertyName);
        Assert.Equal("The xml file field must be a file of type: xml, txt.", error.ErrorMessage);
    }

    [Fact]
    public void Receive_RequiresTheContent()
    {
        var error = Assert.Single(_receive.Validate(new ReceivePassiveInvoiceCommand("a.xml", null)).Errors);

        Assert.Equal("file", error.PropertyName);
        Assert.Equal("The file field is required.", error.ErrorMessage);
    }

    [Fact]
    public void Import_RequiresTheContent() =>
        Assert.Equal("xml_file", Assert.Single(_import.Validate(new ImportSdiPassiveInvoiceCommand("a.xml", null)).Errors).PropertyName);

    [Fact]
    public void Receive_RefusesAFileOverTenMegabytes()
    {
        var content = new string('a', PassiveInvoiceFileLimits.MaxBytes + 1);

        var error = Assert.Single(_receive.Validate(new ReceivePassiveInvoiceCommand("a.xml", content)).Errors);

        Assert.Equal("file", error.PropertyName);
        Assert.Contains("10240 kilobytes", error.ErrorMessage, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invoice.pdf")]
    public void Receive_RefusesAMissingOrUnsupportedFileName(string? name) =>
        Assert.Equal("file", Assert.Single(_receive.Validate(new ReceivePassiveInvoiceCommand(name, "<a/>")).Errors).PropertyName);

    [Fact]
    public void Receive_RefusesATooLongFileName() =>
        Assert.Equal("file", Assert.Single(_receive.Validate(new ReceivePassiveInvoiceCommand(new string('n', 252) + ".xml", "<a/>")).Errors).PropertyName);

    [Fact]
    public void Receive_DoesNotCheckTheFileNameWithoutContent()
    {
        var result = _receive.Validate(new ReceivePassiveInvoiceCommand("invoice.pdf", null));

        Assert.Equal(["file"], result.Errors.Select(e => e.PropertyName));
        Assert.Single(result.Errors);
    }
}
