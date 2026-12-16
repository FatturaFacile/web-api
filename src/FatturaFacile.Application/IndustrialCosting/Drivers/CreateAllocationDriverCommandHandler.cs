// <copyright file="CreateAllocationDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Handles <see cref="CreateAllocationDriverCommand"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateAllocationDriverCommandHandler(IRepository<CostAllocationDriver> drivers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateAllocationDriverCommand, AllocationDriverDto>
{
    /// <inheritdoc/>
    public Task<AllocationDriverDto> Handle(CreateAllocationDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationDriverDto> HandleCoreAsync(CreateAllocationDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = new CostAllocationDriver();
        AllocationDriverRules.Apply(driver, request);
        await AllocationDriverRules.EnsureCodeIsFreeAsync(drivers, driver, cancellationToken).ConfigureAwait(false);
        await drivers.AddAsync(driver, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AllocationDriverDto>(driver);
    }
}
