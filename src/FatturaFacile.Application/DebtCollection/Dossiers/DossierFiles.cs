// <copyright file="DossierFiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Produces the files of an enforcement dossier on demand from its frozen content: the request PDF and the ZIP bundle.</summary>
/// <param name="renderer">The renderer of the request.</param>
/// <param name="noticeRenderer">The renderer of the notices.</param>
/// <param name="notices">The notices.</param>
public sealed class DossierFiles(DossierRenderer renderer, NoticePdfRenderer noticeRenderer, IRepository<DunningNotice> notices)
{
    /// <summary>The media type of the request.</summary>
    public const string PdfType = "application/pdf";

    /// <summary>The media type of the bundle.</summary>
    public const string ZipType = "application/zip";

    /// <summary>Renders the request.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF as a file to download.</returns>
    public Task<NoticeFileDto> PdfAsync(DunningDossier dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return PdfCoreAsync(dossier, cancellationToken);
    }

    /// <summary>Builds the bundle.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ZIP as a file to download.</returns>
    public Task<NoticeFileDto> BundleAsync(DunningDossier dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return BundleCoreAsync(dossier, cancellationToken);
    }

    private async Task<NoticeFileDto> PdfCoreAsync(DunningDossier dossier, CancellationToken cancellationToken)
    {
        var pdf = await renderer.RenderAsync(dossier, cancellationToken).ConfigureAwait(false);
        return new NoticeFileDto(pdf, dossier.Number + ".pdf", PdfType);
    }

    private async Task<NoticeFileDto> BundleCoreAsync(DunningDossier dossier, CancellationToken cancellationToken)
    {
        var pdf = await renderer.RenderAsync(dossier, cancellationToken).ConfigureAwait(false);
        var snapshot = DossierRenderer.SnapshotOf(dossier);
        var numbers = snapshot.Notices.Select(n => n.Number).ToList();
        var found = await notices.ListAsync(n => numbers.Contains(n.Number), cancellationToken).ConfigureAwait(false);
        var pdfs = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var notice in found)
        {
            pdfs[notice.Number] = await noticeRenderer.RenderAsync(notice, cancellationToken).ConfigureAwait(false);
        }

        return new NoticeFileDto(DossierBundleBuilder.Build(dossier, snapshot, pdf, pdfs), dossier.Number + ".zip", ZipType);
    }
}
