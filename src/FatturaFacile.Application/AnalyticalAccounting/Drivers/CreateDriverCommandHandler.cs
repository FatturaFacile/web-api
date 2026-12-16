// <copyright file="CreateDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Handles <see cref="CreateDriverCommand"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateDriverCommandHandler(IRepository<AllocationDriver> drivers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateDriverCommand, DriverDto>
{
    /// <inheritdoc/>
    public Task<DriverDto> Handle(CreateDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DriverDto> HandleCoreAsync(CreateDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = new AllocationDriver { IsSystem = false };
        DriverRules.Apply(driver, request);
        await drivers.AddAsync(driver, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DriverDto>(driver);
    }
}
