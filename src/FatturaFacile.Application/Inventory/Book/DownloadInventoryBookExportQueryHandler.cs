// <copyright file="DownloadInventoryBookExportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Handles <see cref="DownloadInventoryBookExportQuery"/>.
/// </summary>
/// <param name="exports">The stored exports.</param>
/// <param name="access">The current user.</param>
public sealed class DownloadInventoryBookExportQueryHandler(IRepository<InventoryBookExport> exports, InventoryManagerAccess access)
    : IRequestHandler<DownloadInventoryBookExportQuery, InventoryBookDownload>
{
    /// <inheritdoc/>
    public Task<InventoryBookDownload> Handle(DownloadInventoryBookExportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryBookDownload> HandleCoreAsync(DownloadInventoryBookExportQuery request, CancellationToken cancellationToken)
    {
        var export = await exports.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryBookExport), request.Id);
        if (!await access.HoldsAsync(CreateInventoryBookExportCommandHandler.Permission, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.BookExportNotAllowed();
        }

        var book = InventoryBookSerializer.Deserialize(export.Payload);
        return new InventoryBookDownload(InventoryBookSerializer.ToCsv(book), export.Year, export.Checksum);
    }
}
