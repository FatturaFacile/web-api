// <copyright file="UpdateAllocationDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Handles <see cref="UpdateAllocationDriverCommand"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateAllocationDriverCommandHandler(IRepository<CostAllocationDriver> drivers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateAllocationDriverCommand, AllocationDriverDto>
{
    /// <inheritdoc/>
    public Task<AllocationDriverDto> Handle(UpdateAllocationDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationDriverDto> HandleCoreAsync(UpdateAllocationDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.DriverNotFound();
        if (driver.TenantId is null)
        {
            throw IndustrialCostingErrors.GlobalDriver();
        }

        AllocationDriverRules.Apply(driver, request);
        await AllocationDriverRules.EnsureCodeIsFreeAsync(drivers, driver, cancellationToken).ConfigureAwait(false);
        drivers.Update(driver);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationDriverDto>(driver);
    }
}
