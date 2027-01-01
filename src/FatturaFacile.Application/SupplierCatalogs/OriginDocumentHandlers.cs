// <copyright file="OriginDocumentHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The proofs of origin.</summary>
/// <param name="documents">The proofs.</param>
/// <param name="links">The articles of the proofs.</param>
/// <param name="items">The articles.</param>
/// <param name="files">The file store.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="paging">Paging.</param>
/// <param name="executor">Runs the queries.</param>
/// <param name="tenants">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class OriginDocumentHandlers(
    IRepository<SupplierOriginDocument> documents,
    IRepository<SupplierOriginDocumentItem> links,
    IRepository<ExternalCatalogItem> items,
    ISupplierOriginFileStore files,
    CatalogSuppliers suppliers,
    CatalogPaging paging,
    IQueryExecutor executor,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListOriginDocumentsQuery, GridPagedResult<OriginDocumentDto>>,
    IRequestHandler<ListExpiringOriginDocumentsQuery, IReadOnlyList<OriginDocumentDto>>,
    IRequestHandler<GetOriginDocumentQuery, OriginDocumentDto>,
    IRequestHandler<GetOriginDocumentFileQuery, OriginDocumentFileDto>,
    IRequestHandler<SaveOriginDocumentCommand, OriginDocumentDto>,
    IRequestHandler<DeleteOriginDocumentCommand, bool>
{
    private const int ExpiringSoonDays = 30;

    /// <summary>The content type of an accepted proof, <see langword="null"/> for other files.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The content type.</returns>
    public static string? ContentType(string fileName) => Path.GetExtension(fileName)?.ToUpperInvariant() switch
    {
        ".PDF" => "application/pdf",
        ".PNG" => "image/png",
        ".JPG" or ".JPEG" => "image/jpeg",
        _ => null,
    };

    /// <inheritdoc/>
    public Task<GridPagedResult<OriginDocumentDto>> Handle(ListOriginDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = documents.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(d => d.SupplierId == supplierId);
        }

        if (!string.IsNullOrEmpty(request.DocumentType))
        {
            query = query.Where(d => d.DocumentType == request.DocumentType);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(d => d.Status == request.Status);
        }

        if (request.ExpiringWithinDays is { } days)
        {
            var limit = Today().AddDays(Math.Clamp(days, 0, 3650));
            query = query.Where(d => d.ValidUntil != null && d.ValidUntil <= limit);
        }

        return paging.PageAsync<SupplierOriginDocument, OriginDocumentDto>(
            query.OrderByDescending(d => d.IssueDate).ThenByDescending(d => d.Id),
            request.Page,
            request.PerPage,
            rows => MapAsync(rows, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<OriginDocumentDto>> Handle(ListExpiringOriginDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExpiringAsync(request.Days, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OriginDocumentDto> Handle(GetOriginDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OriginDocumentFileDto> Handle(GetOriginDocumentFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return FileAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OriginDocumentDto> Handle(SaveOriginDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOriginDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DeleteAsync(request.Id, cancellationToken);
    }

    private DateOnly Today() => DateOnly.FromDateTime(clock.UtcNow);

    private async Task<IReadOnlyList<OriginDocumentDto>> MapAsync(IReadOnlyList<SupplierOriginDocument> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.Id).ToList();
        var covered = (await links.ListAsync(l => ids.Contains(l.DocumentId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.DocumentId, l => l.ItemId);
        var today = Today();
        return
        [
            .. rows.Select(d =>
            {
                int? left = d.ValidUntil is { } until ? until.DayNumber - today.DayNumber : null;
                var validity = d.Status switch
                {
                    CatalogVocabulary.DocumentRevoked => CatalogVocabulary.DocumentRevoked,
                    _ when left < 0 => "expired",
                    _ when d.IssueDate > today => "not_yet_valid",
                    _ when left <= ExpiringSoonDays => "expiring",
                    _ => "valid",
                };
                return new OriginDocumentDto(
                    d.Id,
                    d.SupplierId,
                    d.DocumentType,
                    d.Number,
                    d.IssueDate,
                    d.ValidUntil,
                    d.IssuingAuthority,
                    d.AgreementCode,
                    d.Status,
                    validity,
                    left,
                    d.FilePath is not null,
                    d.FileName,
                    d.Notes,
                    [.. covered[d.Id]],
                    d.CreatedAt);
            }),
        ];
    }

    private async Task<SupplierOriginDocument> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("origin_document");

    private async Task<OriginDocumentDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var document = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var views = await MapAsync([document], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    private async Task<IReadOnlyList<OriginDocumentDto>> ExpiringAsync(int? days, CancellationToken cancellationToken)
    {
        var limit = Today().AddDays(Math.Clamp(days ?? ExpiringSoonDays, 0, 3650));
        var rows = await executor.ToListAsync(
            documents.Query().Where(d => d.Status == CatalogVocabulary.DocumentActive && d.ValidUntil != null && d.ValidUntil <= limit).OrderBy(d => d.ValidUntil),
            cancellationToken).ConfigureAwait(false);
        return await MapAsync(rows, cancellationToken).ConfigureAwait(false);
    }

    private async Task<OriginDocumentFileDto> FileAsync(Guid id, CancellationToken cancellationToken)
    {
        var document = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var content = document.FilePath is { } path ? await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) : null;
        return content is null
            ? throw CatalogErrors.Missing("file")
            : new OriginDocumentFileDto(content, document.FileMime ?? "application/octet-stream", document.FileName ?? "document");
    }

    private async Task<OriginDocumentDto> SaveAsync(SaveOriginDocumentCommand command, CancellationToken cancellationToken)
    {
        var input = command.Input;
        SupplierOriginDocument document;
        if (command.Id is { } id)
        {
            document = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
            documents.Update(document);
        }
        else
        {
            var supplier = await suppliers.RequireAsync(input.SupplierId, cancellationToken).ConfigureAwait(false);
            document = new SupplierOriginDocument { SupplierId = supplier.Id };
            await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        }

        document.DocumentType = input.DocumentType ?? document.DocumentType;
        document.Number = input.Number?.Trim() ?? document.Number;
        document.IssueDate = input.IssueDate ?? document.IssueDate;
        document.ValidUntil = input.ValidUntil;
        document.IssuingAuthority = input.IssuingAuthority;
        document.AgreementCode = input.AgreementCode;
        document.Status = input.Status ?? document.Status;
        document.Notes = input.Notes;
        if (input.ItemIds is not null)
        {
            await CoverAsync(document, input.ItemIds, cancellationToken).ConfigureAwait(false);
        }

        if (input.File is { } file)
        {
            var path = string.Join('/', "supplier-origin-documents", tenants.TenantId?.ToString("N"), Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant());
            await files.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);
            document.FilePath = path;
            document.FileName = CatalogTextReader.Text(Path.GetFileName(file.FileName), 255);
            document.FileMime = ContentType(file.FileName);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var views = await MapAsync([document], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    private async Task CoverAsync(SupplierOriginDocument document, IReadOnlyList<Guid> itemIds, CancellationToken cancellationToken)
    {
        var wanted = itemIds.Distinct().ToList();
        var supplierId = document.SupplierId;
        if (await items.CountAsync(i => wanted.Contains(i.Id) && i.SupplierId == supplierId, cancellationToken).ConfigureAwait(false) != wanted.Count)
        {
            throw CatalogErrors.Invalid("item_invalid", "item_ids", "The selected item ids are invalid.");
        }

        var documentId = document.Id;
        foreach (var link in await links.ListAsync(l => l.DocumentId == documentId, cancellationToken).ConfigureAwait(false))
        {
            links.Remove(link);
        }

        foreach (var itemId in wanted)
        {
            await links.AddAsync(new SupplierOriginDocumentItem { DocumentId = documentId, ItemId = itemId }, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        documents.Remove(await RequireAsync(id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
