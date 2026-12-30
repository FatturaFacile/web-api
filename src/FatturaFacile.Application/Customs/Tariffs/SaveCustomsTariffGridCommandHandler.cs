// <copyright file="SaveCustomsTariffGridCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="SaveCustomsTariffGridCommand"/>.</summary>
/// <param name="store">The grids.</param>
/// <param name="grids">The grid repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCustomsTariffGridCommandHandler(CustomsTariffStore store, IRepository<CustomsTariffGrid> grids, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCustomsTariffGridCommand, CustomsTariffGridDto>
{
    /// <inheritdoc/>
    public Task<CustomsTariffGridDto> Handle(SaveCustomsTariffGridCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsTariffGridDto> HandleCoreAsync(SaveCustomsTariffGridCommand request, CancellationToken cancellationToken)
    {
        var grid = request.Id is { } id
            ? await store.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : new CustomsTariffGrid();
        grid.Name = request.Name.Or(grid.Name)!;
        grid.ServiceType = request.ServiceType.Or(grid.ServiceType)!;
        grid.Currency = request.Currency.Or(grid.Currency)!;
        grid.ValidFrom = request.ValidFrom.Or(grid.ValidFrom);
        grid.ValidTo = request.ValidTo.Or(grid.ValidTo);
        grid.IsActive = request.IsActive.Or(grid.IsActive) ?? grid.IsActive;

        // The period is checked on the merged values, so that a change of one end alone cannot invert it.
        if (grid.ValidTo < grid.ValidFrom)
        {
            throw RequestValidationException.ForField("valid_to", "The valid to field must be a date after or equal to valid from.");
        }

        if (request.Id is null)
        {
            await grids.AddAsync(grid, cancellationToken).ConfigureAwait(false);
        }

        // Saved before presenting, so that the answer carries the creation time.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(grid);
    }
}
