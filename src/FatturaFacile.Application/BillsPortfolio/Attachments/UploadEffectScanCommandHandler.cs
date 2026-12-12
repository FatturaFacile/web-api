// <copyright file="UploadEffectScanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>Handles <see cref="UploadEffectScanCommand"/> (Laravel "EffectRegistry::attach").</summary>
/// <param name="effects">The effects.</param>
/// <param name="attachments">The scans.</param>
/// <param name="store">The file store.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UploadEffectScanCommandHandler(
    IRepository<PortfolioEffect> effects,
    IRepository<PortfolioEffectAttachment> attachments,
    IPortfolioScanStore store,
    ITenantProvider tenantProvider,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UploadEffectScanCommand, AttachmentDto>
{
    private const int MaxNameLength = 190;

    /// <inheritdoc/>
    public Task<AttachmentDto> Handle(UploadEffectScanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttachmentDto> HandleCoreAsync(UploadEffectScanCommand request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.EffectId, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        var scan = request.Scan!;
        var side = request.Side.Value!;
        var effectId = effect.Id;
        var path = string.Join('/', "bills-portfolio", tenantProvider.TenantId?.ToString() ?? "global", effectId.ToString(), Guid.CreateVersion7().ToString() + ScanTypes.Extension(scan.FileName));
        await store.SaveAsync(path, scan.Content, cancellationToken).ConfigureAwait(false);

        var previous = await attachments.ListAsync(a => a.PortfolioEffectId == effectId && a.Side == side, cancellationToken).ConfigureAwait(false);
        foreach (var old in previous)
        {
            attachments.Remove(old);
        }

        var name = Path.GetFileName(scan.FileName.Replace('\\', '/'));
        var attachment = new PortfolioEffectAttachment(
            effectId,
            side,
            path,
            name[..Math.Min(name.Length, MaxNameLength)],
            ScanTypes.MimeTypeOf(scan.FileName)!,
            scan.Content.Length,
            Convert.ToHexStringLower(SHA256.HashData(scan.Content.Span)));
        await attachments.AddAsync(attachment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var old in previous)
        {
            await store.DeleteAsync(old.StoragePath, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<AttachmentDto>(attachment);
    }
}
