// <copyright file="PurchasesStandInsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PaymentFiles;
using FatturaFacile.Infrastructure.Purchases;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class PurchasesStandInsTests
{
    [Fact]
    public async Task UnavailableSupplierPaymentFileExporter_AlwaysFailsWithTheUnavailableCode()
    {
        var exporter = new UnavailableSupplierPaymentFileExporter();
        var command = new ExportSupplierPaymentFileCommand([Guid.CreateVersion7().ToString()], ExportSupplierPaymentFileCommandValidator.SepaFormat, null, null);

        var error = await Assert.ThrowsAsync<ServiceUnavailableException>(() => exporter.ExportAsync(command, CancellationToken.None));

        Assert.Equal(UnavailableSupplierPaymentFileExporter.UnavailableCode, error.Code);
        Assert.Equal("payment_file_export_unavailable", error.Code);
    }
}
