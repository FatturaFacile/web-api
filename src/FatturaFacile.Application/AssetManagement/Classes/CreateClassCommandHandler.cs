// <copyright file="CreateClassCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Classes;

/// <summary>Handles <see cref="CreateClassCommand"/> (Laravel "AssetCatalogController::storeClass").</summary>
/// <param name="classes">The classes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateClassCommandHandler(IRepository<AssetClass> classes, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateClassCommand, AssetClassDto>
{
    /// <inheritdoc/>
    public Task<AssetClassDto> Handle(CreateClassCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetClassDto> HandleCoreAsync(CreateClassCommand request, CancellationToken cancellationToken)
    {
        var assetClass = new AssetClass
        {
            Code = request.Code.Value!,
            Name = request.Name.Value!,
            Criticality = request.Criticality.Value ?? "medium",
            DefaultMaintenanceIntervalDays = request.DefaultMaintenanceIntervalDays.Value ?? 180,
            RequiresCustodian = request.RequiresCustodian.Value ?? false,
            RequiresCalibration = request.RequiresCalibration.Value ?? false,
            IsActive = true,
        };
        await classes.AddAsync(assetClass, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetClassDto>(assetClass);
    }
}
