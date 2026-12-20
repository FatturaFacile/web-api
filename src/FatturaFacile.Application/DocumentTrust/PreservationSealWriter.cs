// <copyright file="PreservationSealWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Puts files made by the application (the journal book, the payslips) in a package: each file is hashed and copied into the vault, and
/// a package opened by the seal is closed at once, while a package that was given stays open for the caller to close.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents of the packages.</param>
/// <param name="folders">The folders of the document manager.</param>
/// <param name="access">Who may do what.</param>
/// <param name="dmsAccess">The access rules of the document manager.</param>
/// <param name="finder">The document finder.</param>
/// <param name="writer">The writer of documents of the document manager.</param>
/// <param name="vault">The vault.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="sealer">The sealer of packages.</param>
/// <param name="presenter">The presenter of packages.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one writer, injected.")]
public sealed partial class PreservationSealWriter(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    IRepository<DmsFolder> folders,
    TrustAccess access,
    DmsAccess dmsAccess,
    DmsDocumentFinder finder,
    DmsDocumentWriter writer,
    IDmsVault vault,
    ITenantProvider tenant,
    PreservationPackageSealer sealer,
    PreservationPackagePresenter presenter,
    TrustAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    ILogger<PreservationSealWriter> logger)
{
    /// <summary>Seals files.</summary>
    /// <param name="request">What to seal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The package and its new documents.</returns>
    public Task<PreservationSealDto> SealAsync(PreservationSealRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SealCoreAsync(request, cancellationToken);
    }

    private static string TitleOf(string fileName) => Path.GetFileNameWithoutExtension(fileName) is { Length: > 0 } title ? title : fileName;

    private static PreservationPackage NewPackage(PreservationSealRequest request) => new()
    {
        DocumentClass = request.DocumentClass,
        Name = request.PackageName,
        Status = PreservationPackageStatuses.Open,
        PeriodFrom = request.PeriodFrom,
        PeriodTo = request.PeriodTo,
    };

    private static PreservationItem ItemOf(PreservationPackage package, PreservationSealFile file, string storagePath, int sequence) => new()
    {
        PackageId = package.Id,
        Sequence = sequence,
        DocumentClass = package.DocumentClass,
        SourceType = file.SourceType,
        SourceId = file.SourceId,
        FileName = file.FileName,
        MimeType = file.MimeType,
        SizeBytes = file.Content.Length,
        Sha256 = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span)),
        StoragePath = storagePath,
        DocumentType = package.DocumentClass,
        DocumentDate = file.DocumentDate,
        DocumentNumber = file.DocumentNumber,
        CounterpartName = file.CounterpartName,
    };

    private static DmsNewDocument DocumentOf(PreservationSealRequest request, PreservationSealFile file, Guid folderId) => new(
        TitleOf(file.FileName),
        request.DocumentClass,
        folderId,
        IsConfidential: null,
        AllowDuplicate: true,
        new DmsUpload(file.FileName, file.Content),
        file.MimeType,
        new DmsVersionInfo(Comment: null, DmsSources.Preservation),
        DmsAudit.Created);

    [LoggerMessage(Level = LogLevel.Warning, Message = "A file of a failed preservation seal could not be removed from the vault.")]
    private static partial void LogDiscardFailed(ILogger logger, Exception exception);

    private async Task<PreservationSealDto> SealCoreAsync(PreservationSealRequest request, CancellationToken cancellationToken)
    {
        var userId = access.RequireUser();
        if (request.Files.Count == 0)
        {
            throw TrustErrors.NothingToSeal();
        }

        await RequireFolderAsync(request.FolderId, cancellationToken).ConfigureAwait(false);
        var opened = request.PackageId is null;
        var package = opened ? NewPackage(request) : await GivenPackageAsync(request, cancellationToken).ConfigureAwait(false);
        var existing = opened ? [] : await items.ListAsync(i => i.PackageId == request.PackageId!.Value, cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The preservation archive needs a tenant.");
        var stored = new List<string>();
        try
        {
            if (opened)
            {
                await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
            }

            var added = new List<PreservationItem>();
            var documentIds = new List<Guid>();
            var sequence = existing.Count == 0 ? 0 : existing.Max(i => i.Sequence);
            foreach (var file in request.Files)
            {
                if (existing.Any(i => i.SourceId == file.SourceId && string.Equals(i.SourceType, file.SourceType, StringComparison.Ordinal)))
                {
                    throw TrustErrors.ItemDuplicate();
                }

                var receipt = await vault.StoreAsync(tenantId, file.Content, cancellationToken).ConfigureAwait(false);
                stored.Add(receipt.StoragePath);
                var item = ItemOf(package, file, receipt.StoragePath, ++sequence);
                if (request.FolderId is { } folderId)
                {
                    var created = await writer.CreateAsync(DocumentOf(request, file, folderId), cancellationToken).ConfigureAwait(false);
                    documentIds.Add(created.Id);
                    item.MetadataJson = PreservationJson.Write(new Dictionary<string, object?>(StringComparer.Ordinal) { ["document_id"] = created.Id, ["folder_id"] = folderId });
                }

                await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
                added.Add(item);
            }

            var all = existing.Concat(added).OrderBy(i => i.Sequence).ToList();
            package.ItemsCount = all.Count;
            package.TotalBytes = all.Sum(i => i.SizeBytes);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (opened)
            {
                await sealer.SealAsync(package, all, userId, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                packages.Update(package);
            }

            await audit.AppendPackageAsync(
                TrustAudit.Sealed,
                package,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["document_class"] = request.DocumentClass,
                    ["files"] = added.Count,
                    ["sealed"] = opened,
                    ["folder_id"] = request.FolderId,
                },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var status = package.Status;
            return new PreservationSealDto
            {
                Package = await presenter.PresentAsync(package, cancellationToken).ConfigureAwait(false),
                Items = [.. added.Select(i => mapper.Map<PreservationItemDto>(i) with { PackageStatus = status })],
                DocumentIds = documentIds,
                Sealed = opened,
            };
        }
        catch
        {
            await DiscardAsync(stored).ConfigureAwait(false);
            throw;
        }
    }

    private async Task RequireFolderAsync(Guid? folderId, CancellationToken cancellationToken)
    {
        if (folderId is not { } id)
        {
            return;
        }

        if (!await folders.AnyAsync(f => f.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("folder_id", "The selected folder id is invalid.");
        }

        var viewer = await dmsAccess.ViewerAsync(cancellationToken).ConfigureAwait(false);
        await finder.RequireFolderAsync(id, viewer, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PreservationPackage> GivenPackageAsync(PreservationSealRequest request, CancellationToken cancellationToken)
    {
        var package = await packages.GetByIdAsync(request.PackageId!.Value, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        return package switch
        {
            _ when !string.Equals(package.Status, PreservationPackageStatuses.Open, StringComparison.Ordinal) => throw TrustErrors.PackageNotOpen(),
            _ when !string.Equals(package.DocumentClass, request.DocumentClass, StringComparison.Ordinal) => throw TrustErrors.SealClassMismatch(request.DocumentClass),
            _ => package,
        };
    }

    private async Task DiscardAsync(IReadOnlyList<string> storagePaths)
    {
        foreach (var path in storagePaths)
        {
            try
            {
                await vault.DeleteAsync(path).ConfigureAwait(false);
            }
            catch (IOException exception)
            {
                LogDiscardFailed(logger, exception);
            }
        }
    }
}
