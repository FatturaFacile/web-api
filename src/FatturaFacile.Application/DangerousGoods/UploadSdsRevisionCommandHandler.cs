// <copyright file="UploadSdsRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Stores a draft revision.</summary>
/// <param name="products">The products dependency.</param>
/// <param name="revisions">The revisions dependency.</param>
/// <param name="storage">The storage dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
/// <param name="tenant">The tenant dependency.</param>
public sealed class UploadSdsRevisionCommandHandler(
    DangerousProducts products,
    IRepository<SdsDocumentRevision> revisions,
    SafetySheetFileStorage storage,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ITenantProvider tenant)
    : IRequestHandler<UploadSdsRevisionCommand, SdsRevisionDto>
{
    /// <inheritdoc/>
    public Task<SdsRevisionDto> Handle(UploadSdsRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdsRevisionDto> HandleCoreAsync(UploadSdsRevisionCommand request, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(request.ProductId, cancellationToken).ConfigureAwait(false);
        var id = product.Id;
        var language = request.Language.Value!;
        var existing = await revisions.ListAsync(r => r.ProductId == id && r.Language == language, cancellationToken).ConfigureAwait(false);
        var version = string.IsNullOrEmpty(request.VersionNumber.Value)
            ? (existing.Select(r => int.TryParse(r.VersionNumber.Split('.')[0], NumberStyles.None, CultureInfo.InvariantCulture, out var major) ? major : 0).DefaultIfEmpty(0).Max() + 1).ToString(CultureInfo.InvariantCulture) + ".0"
            : request.VersionNumber.Value;
        if (existing.Any(r => string.Equals(r.VersionNumber, version, StringComparison.Ordinal)))
        {
            throw DangerousGoodsErrors.Rule("dg_sds_version_exists", ("version", version), ("language", language));
        }

        var file = request.File!;
        var directory = string.Join('/', "dangerous-goods", "sds", tenant.TenantId?.ToString("D"), id.ToString("D"), language);
        var stored = await storage.SaveAsync(directory, file, cancellationToken).ConfigureAwait(false);
        var revision = new SdsDocumentRevision
        {
            ProductId = id,
            VersionNumber = version,
            RevisionDate = request.RevisionDate.Value!.Value,
            EffectiveDate = request.EffectiveDate.Value,
            Language = language,
            FilePath = stored.Path,
            FileName = stored.FileName,
            FileHashSha256 = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span)),
            ReachCompliant = request.ReachCompliant.Value ?? true,
            OpchimCompliant = request.OpchimCompliant.Value ?? false,
            IsExtendedSds = request.IsExtendedSds.Value ?? false,
            ChangeSummary = request.ChangeSummary.Value,
        };
        await revisions.AddAsync(revision, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SdsRevisionDto>(revision);
    }
}
