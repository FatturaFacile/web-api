// <copyright file="UpdateDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Handles <see cref="UpdateDriverCommand"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateDriverCommandHandler(IRepository<AllocationDriver> drivers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateDriverCommand, DriverDto>
{
    /// <inheritdoc/>
    public Task<DriverDto> Handle(UpdateDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DriverDto> HandleCoreAsync(UpdateDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.DriverNotFound();
        DriverRules.Apply(driver, request);
        drivers.Update(driver);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DriverDto>(driver);
    }
}
