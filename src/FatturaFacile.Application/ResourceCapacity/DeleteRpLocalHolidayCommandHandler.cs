// <copyright file="DeleteRpLocalHolidayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="DeleteRpLocalHolidayCommand"/>.</summary>
/// <param name="holidays">The holidays.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRpLocalHolidayCommandHandler(
    IRepository<RpLocalHoliday> holidays,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteRpLocalHolidayCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRpLocalHolidayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRpLocalHolidayCommand request, CancellationToken cancellationToken)
    {
        var holiday = await holidays.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (holiday?.TenantId is null)
        {
            throw RpErrors.LocalHolidayNotFound();
        }

        holidays.Remove(holiday);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
