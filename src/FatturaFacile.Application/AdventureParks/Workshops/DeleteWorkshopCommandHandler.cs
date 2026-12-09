// <copyright file="DeleteWorkshopCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Handles <see cref="DeleteWorkshopCommand"/>.
/// </summary>
/// <param name="catalogue">The catalogue.</param>
/// <param name="workshops">The workshops.</param>
/// <param name="usage">Tells whether the workshop is booked.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkshopCommandHandler(
    WorkshopCatalogue catalogue,
    IRepository<EducationalWorkshop> workshops,
    IWorkshopUsageChecker usage,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkshopCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWorkshopCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var workshop = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        if (workshop.TenantId is null)
        {
            throw AdventureParksErrors.Global(workshop.Code);
        }

        if (await usage.IsUsedAsync(workshop.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AdventureParksErrors.Booked(workshop.Code);
        }

        workshops.Remove(workshop);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
