// <copyright file="CreateLocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Handles <see cref="CreateLocationCommand"/> (Laravel "AssetCatalogController::storeLocation").</summary>
/// <param name="locations">The locations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateLocationCommandHandler(IRepository<AssetLocation> locations, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateLocationCommand, AssetLocationDto>
{
    /// <inheritdoc/>
    public Task<AssetLocationDto> Handle(CreateLocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetLocationDto> HandleCoreAsync(CreateLocationCommand request, CancellationToken cancellationToken)
    {
        var location = new AssetLocation();
        LocationRules.Apply(location, request);
        await locations.AddAsync(location, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetLocationDto>(location);
    }
}
