// <copyright file="DeleteShiftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Handles <see cref="DeleteShiftCommand"/>: an unknown shift, or one of another company, is a 404.
/// </summary>
/// <param name="shifts">The shifts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteShiftCommandHandler(IRepository<EmployeeShift> shifts, IUnitOfWork unitOfWork) : IRequestHandler<DeleteShiftCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteShiftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await shifts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("shift", request.Id);
        shifts.Remove(shift);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
