// <copyright file="ArubaInvoiceImporterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The paths of the import of a received invoice that do not reach the registration of the supplier invoice.</summary>
public sealed class ArubaInvoiceImporterTests
{
    private readonly Mock<IArubaGateway> _gateway = new();
    private readonly Mock<IArubaFileStore> _files = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    /// <summary>An invoice that was imported is returned as it is, without reading any file.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_ReturnsAnInvoiceThatWasImported()
    {
        var imported = new ArubaTransmission { PassiveInvoiceId = Guid.NewGuid() };

        var result = await Importer().ImportAsync(imported, CancellationToken.None);

        Assert.Same(imported, result);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Importer().ImportAsync(null!, CancellationToken.None));
    }

    /// <summary>An invoice whose file is neither stored nor at Aruba cannot be imported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_NeedsTheFile()
    {
        var gone = new ArubaTransmission { ArubaId = "A1", Direction = "in" };
        _gateway.Setup(g => g.GetInvoiceFileAsync("A1", "in", "xml", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Importer().ImportAsync(gone, CancellationToken.None));
    }

    private ArubaInvoiceImporter Importer() => new(
        new ArubaTransmissionFinder(new Mock<IRepository<ArubaTransmission>>().Object),
        new Mock<IRepository<ArubaTransmission>>().Object,
        new ArubaDocumentReader(new ArubaFileStorage(_files.Object, _tenants.Object), _gateway.Object),
        envelope: null!,
        receiver: null!,
        new Mock<IDateTimeProvider>().Object,
        _unitOfWork.Object);
}
