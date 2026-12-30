// <copyright file="DownloadTaxF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="DownloadTaxF24Query"/>.</summary>
/// <param name="store">The delegations.</param>
/// <param name="files">The file store.</param>
public sealed class DownloadTaxF24QueryHandler(TaxF24Store store, ITreasuryFileStore files) : IRequestHandler<DownloadTaxF24Query, TaxFileDto>
{
    /// <inheritdoc/>
    public Task<TaxFileDto> Handle(DownloadTaxF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxFileDto> HandleCoreAsync(DownloadTaxF24Query request, CancellationToken cancellationToken)
    {
        var f24 = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(request.Kind, "pdf", StringComparison.Ordinal))
        {
            return await StoredAsync(f24.PdfPath, "application/pdf", f24.Reference + ".pdf", cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(request.Kind, "quietanza", StringComparison.Ordinal))
        {
            var extension = Path.GetExtension(f24.QuietanzaPdfPath) ?? string.Empty;
            var type = extension switch { ".xml" => "application/xml", ".txt" => "text/plain", _ => "application/pdf" };
            return await StoredAsync(f24.QuietanzaPdfPath, type, f24.Reference + "-quietanza" + extension, cancellationToken).ConfigureAwait(false);
        }

        return f24.TelematicFileContent is { } content
            ? new TaxFileDto(Encoding.UTF8.GetBytes(content), "text/plain", f24.TelematicFileName ?? f24.Reference)
            : throw TaxPaymentErrors.F24NotExported();
    }

    private async Task<TaxFileDto> StoredAsync(string? path, string contentType, string fileName, CancellationToken cancellationToken)
    {
        var content = path is null ? null : await files.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return content is null ? throw TaxPaymentErrors.FileUnavailable() : new TaxFileDto(content, contentType, fileName);
    }
}
