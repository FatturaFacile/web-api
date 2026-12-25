// <copyright file="SyncGeoPriceOverridesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="SyncGeoPriceOverridesCommand"/>.</summary>
/// <param name="writer">The item price writer.</param>
/// <param name="views">The price list views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncGeoPriceOverridesCommandHandler(GeoPriceOverrideWriter writer, GeoPriceListViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncGeoPriceOverridesCommand, GeoPriceListDto>
{
    /// <inheritdoc/>
    public Task<GeoPriceListDto> Handle(SyncGeoPriceOverridesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeoPriceListDto> HandleCoreAsync(SyncGeoPriceOverridesCommand request, CancellationToken cancellationToken)
    {
        var list = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await writer.ReplaceAsync(list.Id, request.Overrides ?? [], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(list, cancellationToken).ConfigureAwait(false);
    }
}
