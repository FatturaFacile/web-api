// <copyright file="CreatePreservationBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>
/// Handles <see cref="CreatePreservationBatchCommand"/>: a package of the class of the batch is opened and the active documents of the
/// document manager created in the period, as far as the caller may see them, are hashed and copied into the vault.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents of the packages.</param>
/// <param name="documents">The documents of the document manager.</param>
/// <param name="tenants">The companies.</param>
/// <param name="access">Who may do what.</param>
/// <param name="dmsAccess">The access rules of the document manager.</param>
/// <param name="archiver">The archiver that hashes the files and copies them into the vault.</param>
/// <param name="vault">The vault.</param>
/// <param name="tenant">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="presenter">The presenter of the batches.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one handler, injected.")]
public sealed class CreatePreservationBatchCommandHandler(
    IRepository<PreservationBatch> batches,
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    IRepository<DmsDocument> documents,
    IRepository<Tenant> tenants,
    TrustAccess access,
    DmsAccess dmsAccess,
    PreservationDocumentArchiver archiver,
    IDmsVault vault,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    DigitalPreservationAudit audit,
    PreservationBatchPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePreservationBatchCommand, PreservationBatchDto>
{
    private const string SwissCountry = "CH";

    /// <inheritdoc/>
    public Task<PreservationBatchDto> Handle(CreatePreservationBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationBatchDto> HandleCoreAsync(CreatePreservationBatchCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        if (!string.Equals(request.DocumentCategory, PreservationDocumentClasses.Document, StringComparison.Ordinal))
        {
            throw BatchErrors.CategoryUnsupported();
        }

        var from = request.PeriodFrom!.Value;
        var to = request.PeriodTo!.Value;
        var collected = await CollectAsync(from, to, cancellationToken).ConfigureAwait(false);
        if (collected.Count == 0)
        {
            throw BatchErrors.NothingToCollect();
        }

        var now = clock.UtcNow;
        var existing = await batches.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var number = string.Create(CultureInfo.InvariantCulture, $"PB-{now.Year}-{existing + 1:D5}");
        var package = new PreservationPackage
        {
            DocumentClass = request.DocumentCategory!,
            Name = number,
            Status = PreservationPackageStatuses.Open,
            PeriodFrom = from,
            PeriodTo = to,
        };
        await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
        var stored = new List<PreservationItem>(collected.Count);
        try
        {
            foreach (var document in collected)
            {
                var details = new PreservationItemDetails(DateOnly.FromDateTime(document.CreatedAt ?? now), DocumentNumber: null, CounterpartName: null, CounterpartVatNumber: null);
                var item = await archiver.ArchiveAsync(package, document, stored.Count + 1, details, cancellationToken).ConfigureAwait(false);
                stored.Add(item);
                await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            }

            package.ItemsCount = stored.Count;
            package.TotalBytes = stored.Sum(i => i.SizeBytes);
            var batch = new PreservationBatch
            {
                PackageId = package.Id,
                BatchNumber = number,
                Jurisdiction = request.Jurisdiction ?? await DefaultJurisdictionAsync(cancellationToken).ConfigureAwait(false),
                DocumentCategory = request.DocumentCategory!,
                PeriodFrom = from,
                PeriodTo = to,
                Status = PreservationBatchStatuses.Draft,
            };
            await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
            await audit.AppendBatchAsync(
                DigitalPreservationAudit.BatchCreated,
                batch,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["batch_number"] = number,
                    ["jurisdiction"] = batch.Jurisdiction,
                    ["document_category"] = batch.DocumentCategory,
                    ["items"] = stored.Count,
                },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return presenter.Present(batch, package);
        }
        catch (Exception)
        {
            foreach (var item in stored)
            {
                await vault.DeleteAsync(item.StoragePath).ConfigureAwait(false);
            }

            throw;
        }
    }

    private async Task<IReadOnlyList<DmsDocument>> CollectAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var viewer = await dmsAccess.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var candidates = (await documents.ListAsync(d => d.Status == DmsDocumentStatuses.Active && d.CreatedAt >= start && d.CreatedAt < end, cancellationToken).ConfigureAwait(false))
            .OrderBy(d => d.CreatedAt)
            .ThenBy(d => d.Id)
            .ToList();
        if (viewer.IsManager)
        {
            return candidates;
        }

        var visible = new List<DmsDocument>(candidates.Count);
        foreach (var candidate in candidates)
        {
            if (await dmsAccess.CanSeeDocumentAsync(candidate.Id, viewer, cancellationToken).ConfigureAwait(false))
            {
                visible.Add(candidate);
            }
        }

        return visible;
    }

    private async Task<string> DefaultJurisdictionAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The preservation archive needs a tenant.");
        var company = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return string.Equals(company?.Country, SwissCountry, StringComparison.Ordinal) ? PreservationJurisdictions.Switzerland : PreservationJurisdictions.Italy;
    }
}
