// <copyright file="GetPreservationPackageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="GetPreservationPackageQuery"/>.</summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="logger">The access log.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPreservationPackageQueryHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    PreservationPackagePresenter presenter,
    PreservationAccessLogger logger,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetPreservationPackageQuery, PreservationPackageDto>
{
    /// <inheritdoc/>
    public Task<PreservationPackageDto> Handle(GetPreservationPackageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationPackageDto> HandleCoreAsync(GetPreservationPackageQuery request, CancellationToken cancellationToken)
    {
        var package = await packages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        var packageId = package.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        var view = await presenter.PresentAsync(package, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(
            package.Id,
            PreservationAccessLogger.ViewAction,
            request.IpAddress,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["items"] = rows.Count },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return view with { Items = [.. rows.Select(r => mapper.Map<PreservationItemDto>(r) with { PackageStatus = package.Status })] };
    }
}
