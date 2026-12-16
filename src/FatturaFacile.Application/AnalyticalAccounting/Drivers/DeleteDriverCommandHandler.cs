// <copyright file="DeleteDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Handles <see cref="DeleteDriverCommand"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDriverCommandHandler(IRepository<AllocationDriver> drivers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDriverCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.DriverNotFound();
        if (driver.IsSystem)
        {
            throw AnalyticalErrors.SystemDriver();
        }

        drivers.Remove(driver);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
