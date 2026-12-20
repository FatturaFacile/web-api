// <copyright file="ArubaDocumentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the files of an invoice: the stored copy first, then Aruba, which keeps the copy it returns.</summary>
/// <param name="storage">The file storage.</param>
/// <param name="gateway">The Aruba gateway.</param>
public sealed class ArubaDocumentReader(ArubaFileStorage storage, IArubaGateway gateway)
{
    /// <summary>Reads the XML file of an invoice; a file fetched from Aruba is stored on the transmission (the caller saves).</summary>
    /// <param name="transmission">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when it is neither stored nor available at Aruba.</returns>
    public Task<byte[]?> XmlAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return XmlCoreAsync(transmission, cancellationToken);
    }

    private async Task<byte[]?> XmlCoreAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        if (transmission.XmlPath is { } path && await storage.ReadAsync(path, cancellationToken).ConfigureAwait(false) is { } stored)
        {
            return stored;
        }

        if (transmission.ArubaId is not { } arubaId)
        {
            return null;
        }

        var fetched = await gateway.GetInvoiceFileAsync(arubaId, transmission.Direction, ArubaDownloadTypes.Xml, cancellationToken).ConfigureAwait(false);
        if (fetched is null)
        {
            return null;
        }

        transmission.XmlPath = await storage.SaveAsync("invoices", $"{transmission.Id:N}.xml", fetched, cancellationToken).ConfigureAwait(false);
        return fetched;
    }
}
