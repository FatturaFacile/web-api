// <copyright file="DeleteShiftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="DeleteShiftCommand"/>.</summary>
/// <param name="shifts">The shifts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteShiftCommandHandler(IRepository<Shift> shifts, IUnitOfWork unitOfWork) : IRequestHandler<DeleteShiftCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteShiftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await shifts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShiftErrors.ShiftNotFound();
        shifts.Remove(shift);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
