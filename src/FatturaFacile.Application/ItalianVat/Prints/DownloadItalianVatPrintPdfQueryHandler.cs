// <copyright file="DownloadItalianVatPrintPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Handles <see cref="DownloadItalianVatPrintPdfQuery"/>.
/// </summary>
/// <param name="reader">The print reader.</param>
/// <param name="provider">The sectional provider.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class DownloadItalianVatPrintPdfQueryHandler(
    ItalianVatPrintReader reader,
    ItalianVatSectionProvider provider,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IItalianVatPrintRenderer renderer) : IRequestHandler<DownloadItalianVatPrintPdfQuery, ItalianVatPrintFile>
{
    /// <inheritdoc/>
    public Task<ItalianVatPrintFile> Handle(DownloadItalianVatPrintPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatPrintFile> HandleCoreAsync(DownloadItalianVatPrintPdfQuery query, CancellationToken cancellationToken)
    {
        var print = await reader.FindAsync(query.Id, cancellationToken).ConfigureAwait(false);
        var section = await provider.FindAsync(print.SectionId, cancellationToken).ConfigureAwait(false);
        var rows = await reader.ReadAsync(section, print.Id, includeDeleted: false, cancellationToken).ConfigureAwait(false);
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<ItalianVatPrintLine>> pages = [.. rows.Select(r => r.Line).Chunk(PrintItalianVatRegisterCommandHandler.EntriesPerPage)];
        var document = new ItalianVatPrintDocument(tenant?.LegalName ?? string.Empty, tenant?.VatNumber, section, print, pages);
        var content = await renderer.RenderAsync(document, cancellationToken).ConfigureAwait(false);
        var fileName = string.Create(
            CultureInfo.InvariantCulture,
            $"registro-iva-{section.Code.ToLowerInvariant()}-{print.Year}-{print.PageFrom}.pdf");
        return new ItalianVatPrintFile(fileName, content);
    }
}
