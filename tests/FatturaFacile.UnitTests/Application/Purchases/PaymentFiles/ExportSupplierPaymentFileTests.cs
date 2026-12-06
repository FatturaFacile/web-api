// <copyright file="ExportSupplierPaymentFileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PaymentFiles;

namespace FatturaFacile.UnitTests.Application.Purchases.PaymentFiles;

public sealed class ExportSupplierPaymentFileTests
{
    private readonly ExportSupplierPaymentFileCommandValidator _validator = new();

    [Fact]
    public async Task Handle_DelegatesToTheExporter()
    {
        var command = new ExportSupplierPaymentFileCommand([Guid.NewGuid().ToString()], ExportSupplierPaymentFileCommandValidator.SwissFormat, new DateOnly(2026, 7, 1), Guid.NewGuid());
        var file = new SupplierPaymentFileDto(Guid.NewGuid(), command.Format!, "pain.xml", "<Document/>", 122m, 1);
        var exporter = new Mock<ISupplierPaymentFileExporter>();
        _ = exporter.Setup(e => e.ExportAsync(command, It.IsAny<CancellationToken>())).ReturnsAsync(file);

        var result = await new ExportSupplierPaymentFileCommandHandler(exporter.Object).Handle(command, CancellationToken.None);

        Assert.Same(file, result);
    }

    [Fact]
    public async Task Handle_PropagatesTheExporterFailure()
    {
        var exporter = new Mock<ISupplierPaymentFileExporter>();
        _ = exporter
            .Setup(e => e.ExportAsync(It.IsAny<ExportSupplierPaymentFileCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ServiceUnavailableException("payment_file_export_unavailable", "Unavailable."));

        var exception = await Assert.ThrowsAsync<ServiceUnavailableException>(() =>
            new ExportSupplierPaymentFileCommandHandler(exporter.Object).Handle(new ExportSupplierPaymentFileCommand(["a"], "sepa_pain_001_it", null, null), CancellationToken.None));

        Assert.Equal("payment_file_export_unavailable", exception.Code);
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ExportSupplierPaymentFileCommandHandler(new Mock<ISupplierPaymentFileExporter>().Object).Handle(null!, CancellationToken.None));

    [Theory]
    [InlineData(ExportSupplierPaymentFileCommandValidator.SepaFormat)]
    [InlineData(ExportSupplierPaymentFileCommandValidator.SwissFormat)]
    public void Validate_AcceptsTheSupportedFormats(string format) =>
        Assert.True(_validator.Validate(new ExportSupplierPaymentFileCommand(["a"], format, null, null)).IsValid);

    [Fact]
    public void Validate_RequiresTheInvoicesAndTheFormat()
    {
        var result = _validator.Validate(new ExportSupplierPaymentFileCommand(null, null, null, null));

        Assert.Equal(["Format", "invoice_ids"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Validate_RefusesAnEmptyInvoiceListAndAnUnknownFormat()
    {
        var result = _validator.Validate(new ExportSupplierPaymentFileCommand([], "csv", null, null));

        Assert.Equal(["Format", "invoice_ids"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected format is invalid.", StringComparison.Ordinal));
    }
}
