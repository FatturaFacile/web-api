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
        return FileAsync(transmission, ArubaDownloadTypes.Xml, transmission.XmlPath, path => transmission.XmlPath = path, "xml", cancellationToken);
    }

    /// <summary>Reads the ZIP file of an invoice; a file fetched from Aruba is stored on the transmission (the caller saves).</summary>
    /// <param name="transmission">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when it is neither stored nor available at Aruba.</returns>
    public Task<byte[]?> ZipAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return FileAsync(transmission, ArubaDownloadTypes.Zip, transmission.ZipPath, path => transmission.ZipPath = path, "zip", cancellationToken);
    }

    /// <summary>Reads the proof of preservation of an invoice; a file fetched from Aruba is stored on the transmission (the caller saves).</summary>
    /// <param name="transmission">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when it is neither stored nor available at Aruba.</returns>
    public Task<byte[]?> PddAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return transmission.PddPath is null && !transmission.PddAvailable
            ? Task.FromResult<byte[]?>(null)
            : FileAsync(transmission, ArubaDownloadTypes.Pdd, transmission.PddPath, path => transmission.PddPath = path, "pdf", cancellationToken);
    }

    private async Task<byte[]?> FileAsync(
        ArubaTransmission transmission,
        string documentType,
        string? storedPath,
        Action<string> keep,
        string extension,
        CancellationToken cancellationToken)
    {
        if (storedPath is not null && await storage.ReadAsync(storedPath, cancellationToken).ConfigureAwait(false) is { } stored)
        {
            return stored;
        }

        if (transmission.ArubaId is not { } arubaId)
        {
            return null;
        }

        var fetched = await gateway.GetInvoiceFileAsync(arubaId, transmission.Direction, documentType, cancellationToken).ConfigureAwait(false);
        if (fetched is null)
        {
            return null;
        }

        keep(await storage.SaveAsync("invoices", $"{transmission.Id:N}.{extension}", fetched, cancellationToken).ConfigureAwait(false));
        return fetched;
    }
}
