// <copyright file="ListPreservationPackagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ListPreservationPackagesQuery"/>: the packages, newest first, with their latest integrity check; the reading is written in the access log.</summary>
/// <param name="packages">The packages.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="logger">The access log.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListPreservationPackagesQueryHandler(
    IRepository<PreservationPackage> packages,
    PreservationPackagePresenter presenter,
    PreservationAccessLogger logger,
    IGridQuery gridQuery,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListPreservationPackagesQuery, GridResult<PreservationPackageDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PreservationPackageDto>> Handle(ListPreservationPackagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PreservationPackageDto>> HandleCoreAsync(ListPreservationPackagesQuery request, CancellationToken cancellationToken)
    {
        var query = packages.Query();
        if (request.DocumentClass is { } documentClass)
        {
            query = query.Where(p => p.DocumentClass == documentClass);
        }

        if (request.Status is { } status)
        {
            query = query.Where(p => p.Status == status);
        }

        var ordered = query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PreservationListings.Packages, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["document_class"] = request.DocumentClass,
            ["status"] = request.Status,
            ["total"] = result.Page?.Total,
        };
        await logger.RecordAsync(packageId: null, PreservationAccessLogger.ListAction, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(mapper.Map<PreservationPackageDto>);
        }

        var build = await presenter.BuilderAsync([.. page.Items.Select(p => p.Id)], cancellationToken).ConfigureAwait(false);
        return result.Map(build);
    }
}
