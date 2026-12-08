// <copyright file="DownloadItalianVatCuPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Handles <see cref="DownloadItalianVatCuPdfQuery"/>.
/// </summary>
/// <param name="certifications">The certifications.</param>
/// <param name="senders">The sender reader.</param>
/// <param name="renderer">The renderer.</param>
public sealed class DownloadItalianVatCuPdfQueryHandler(
    IRepository<ItalianVatCuCertification> certifications,
    ItalianVatCuSenderReader senders,
    IItalianVatCuRenderer renderer) : IRequestHandler<DownloadItalianVatCuPdfQuery, ItalianVatExportFile>
{
    /// <inheritdoc />
    public Task<ItalianVatExportFile> Handle(DownloadItalianVatCuPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatExportFile> HandleCoreAsync(DownloadItalianVatCuPdfQuery query, CancellationToken cancellationToken)
    {
        var found = await certifications.ListAsync(c => c.Id == query.Id, cancellationToken).ConfigureAwait(false);
        var certification = found.Count > 0 ? found[0] : throw ItalianVatCuRefusals.CertificationMissing();
        var sender = await senders.ReadAsync(cancellationToken).ConfigureAwait(false);
        var content = await renderer.RenderAsync(new ItalianVatCuDocument(sender, certification), cancellationToken).ConfigureAwait(false);
        var identifier = new string([.. (certification.RecipientTaxCode ?? certification.RecipientVatNumber ?? string.Empty).Where(char.IsAsciiLetterOrDigit)]);
        var fileName = string.Create(CultureInfo.InvariantCulture, $"cu-{certification.Year}-{identifier}-{certification.ReasonCode}.pdf");
        return new ItalianVatExportFile(fileName, "application/pdf", content);
    }
}
