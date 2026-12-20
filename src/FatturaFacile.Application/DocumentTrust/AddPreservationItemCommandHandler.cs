// <copyright file="AddPreservationItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="AddPreservationItemCommand"/>: the current file of a document the caller may see is hashed and copied into
/// the vault, so the package keeps its own copy; only packages of the class dms_document take documents here.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents of the packages.</param>
/// <param name="access">Who may do what.</param>
/// <param name="dmsAccess">The access rules of the document manager.</param>
/// <param name="finder">The document finder.</param>
/// <param name="archiver">The archiver that hashes the file and copies it into the vault.</param>
/// <param name="vault">The vault.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddPreservationItemCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    TrustAccess access,
    DmsAccess dmsAccess,
    DmsDocumentFinder finder,
    PreservationDocumentArchiver archiver,
    IDmsVault vault,
    TrustAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddPreservationItemCommand, PreservationItemDto>
{
    /// <summary>The kind of record the documents come from.</summary>
    public const string SourceType = "dms_document";

    /// <inheritdoc/>
    public Task<PreservationItemDto> Handle(AddPreservationItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationItemDto> HandleCoreAsync(AddPreservationItemCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var package = await packages.GetByIdAsync(request.PackageId, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        if (!string.Equals(package.Status, PreservationPackageStatuses.Open, StringComparison.Ordinal))
        {
            throw TrustErrors.PackageNotOpen();
        }

        if (!string.Equals(package.DocumentClass, PreservationDocumentClasses.Document, StringComparison.Ordinal))
        {
            throw TrustErrors.SourceUnsupported();
        }

        var sourceId = request.SourceId!.Value;
        var viewer = await dmsAccess.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(sourceId, viewer, cancellationToken).ConfigureAwait(false);
        var packageId = package.Id;
        var existing = await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false);
        if (existing.Any(i => i.SourceId == sourceId))
        {
            throw TrustErrors.ItemDuplicate();
        }

        var details = new PreservationItemDetails(request.DocumentDate, request.DocumentNumber, request.CounterpartName, request.CounterpartVatNumber);
        var item = await archiver.ArchiveAsync(package, document, existing.Count == 0 ? 1 : existing.Max(i => i.Sequence) + 1, details, cancellationToken).ConfigureAwait(false);
        package.ItemsCount = existing.Count + 1;
        package.TotalBytes = existing.Sum(i => i.SizeBytes) + item.SizeBytes;
        try
        {
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            packages.Update(package);
            await audit.AppendPackageAsync(
                TrustAudit.ItemAdded,
                package,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["source_id"] = sourceId, ["sequence"] = item.Sequence, ["sha256"] = item.Sha256 },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception)
        {
            await vault.DeleteAsync(item.StoragePath).ConfigureAwait(false);
            throw;
        }

        return mapper.Map<PreservationItemDto>(item) with { PackageStatus = package.Status };
    }
}
