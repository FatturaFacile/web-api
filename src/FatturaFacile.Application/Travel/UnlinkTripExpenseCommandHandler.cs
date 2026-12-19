// <copyright file="UnlinkTripExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="UnlinkTripExpenseCommand"/>.</summary>
/// <param name="links">The expense links.</param>
/// <param name="access">The trip access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnlinkTripExpenseCommandHandler(IRepository<TravelTripExpense> links, TravelTripAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<UnlinkTripExpenseCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(UnlinkTripExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(UnlinkTripExpenseCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireWorkingAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var link = (await links.ListAsync(l => l.TripId == trip.Id && l.ExpenseId == request.ExpenseId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw TravelErrors.ExpenseLinkNotFound();
        links.Remove(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
