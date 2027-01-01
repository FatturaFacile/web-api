// <copyright file="CatalogImportHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The import runs.</summary>
/// <param name="imports">The runs.</param>
/// <param name="importer">Reads the files.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="paging">Paging.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CatalogImportHandlers(
    IRepository<ExternalCatalogImport> imports,
    CatalogImporter importer,
    CatalogSuppliers suppliers,
    CatalogPaging paging,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListCatalogImportsQuery, GridPagedResult<CatalogImportDto>>,
    IRequestHandler<GetCatalogImportQuery, CatalogImportDto>,
    IRequestHandler<StartCatalogImportCommand, CatalogImportDto>,
    IRequestHandler<ImportMetelDiscountsCommand, CatalogImportDto>,
    IRequestHandler<DeleteCatalogImportCommand, bool>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<CatalogImportDto>> Handle(ListCatalogImportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = imports.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(i => i.Status == request.Status);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(i => i.SupplierId == supplierId);
        }

        return paging.PageAsync<ExternalCatalogImport, CatalogImportDto>(
            query.OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id),
            request.Page,
            request.PerPage,
            async rows =>
            {
                var names = await suppliers.NamesAsync(rows.Select(r => r.SupplierId), cancellationToken).ConfigureAwait(false);
                return [.. rows.Select(r => CatalogImportViews.Map(r, names.GetValueOrDefault(r.SupplierId)))];
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CatalogImportDto> Handle(GetCatalogImportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CatalogImportDto> Handle(StartCatalogImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return importer.ImportItemsAsync(request.Input, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CatalogImportDto> Handle(ImportMetelDiscountsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return importer.ImportDiscountsAsync(request.Input, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCatalogImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DeleteAsync(request.Id, cancellationToken);
    }

    private async Task<CatalogImportDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await imports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("import");
        var names = await suppliers.NamesAsync([row.SupplierId], cancellationToken).ConfigureAwait(false);
        return CatalogImportViews.Map(row, names.GetValueOrDefault(row.SupplierId));
    }

    private async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await imports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("import");
        imports.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
