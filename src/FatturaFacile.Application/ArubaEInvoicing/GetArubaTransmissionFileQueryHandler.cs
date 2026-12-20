// <copyright file="GetArubaTransmissionFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="GetArubaTransmissionFileQuery"/>: the stored copy is served, otherwise the file is fetched from Aruba and kept
/// for the next time.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="documents">The reader of the invoice files.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetArubaTransmissionFileQueryHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaTransmission> transmissions,
    ArubaDocumentReader documents,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetArubaTransmissionFileQuery, ArubaFileDto>
{
    private const string SignedExtension = ".p7m";

    /// <inheritdoc/>
    public Task<ArubaFileDto> Handle(GetArubaTransmissionFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Stem(string fileName) =>
        Path.GetFileNameWithoutExtension(fileName.EndsWith(SignedExtension, StringComparison.OrdinalIgnoreCase) ? fileName[..^SignedExtension.Length] : fileName);

    private static async Task<ArubaFileDto> ReadAsync(Func<Task<byte[]?>> reading, Func<EntityNotFoundException> missing, string fileName, string contentType) =>
        await reading().ConfigureAwait(false) is { } content ? new ArubaFileDto(content, fileName, contentType) : throw missing();

    private async Task<ArubaFileDto> HandleCoreAsync(GetArubaTransmissionFileQuery request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, request.Direction, cancellationToken).ConfigureAwait(false);
        var before = (transmission.XmlPath, transmission.ZipPath, transmission.PddPath);
        var file = request.Document switch
        {
            ArubaDownloadTypes.Zip => await ReadAsync(() => documents.ZipAsync(transmission, cancellationToken), ArubaErrors.DocumentUnavailable, $"{Stem(transmission.Filename)}.zip", "application/zip").ConfigureAwait(false),
            ArubaDownloadTypes.Pdd => await ReadAsync(() => documents.PddAsync(transmission, cancellationToken), ArubaErrors.ProofNotAvailable, $"pdd-{transmission.Id:N}.pdf", "application/pdf").ConfigureAwait(false),
            _ => await ReadAsync(
                () => documents.XmlAsync(transmission, cancellationToken),
                ArubaErrors.DocumentUnavailable,
                transmission.Filename,
                transmission.Filename.EndsWith(SignedExtension, StringComparison.OrdinalIgnoreCase) ? "application/pkcs7-mime" : "application/xml").ConfigureAwait(false),
        };
        if (before != (transmission.XmlPath, transmission.ZipPath, transmission.PddPath))
        {
            transmissions.Update(transmission);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return file;
    }
}
