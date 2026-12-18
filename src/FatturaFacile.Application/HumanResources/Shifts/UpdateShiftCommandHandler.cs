// <copyright file="UpdateShiftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="UpdateShiftCommand"/>.</summary>
/// <param name="shifts">The shifts.</param>
/// <param name="writer">The shift writer.</param>
public sealed class UpdateShiftCommandHandler(IRepository<Shift> shifts, ShiftWriter writer) : IRequestHandler<UpdateShiftCommand, ShiftDto>
{
    /// <inheritdoc/>
    public Task<ShiftDto> Handle(UpdateShiftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftDto> HandleCoreAsync(UpdateShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await shifts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShiftErrors.ShiftNotFound();
        return await writer.SaveAsync(shift, request, creating: false, cancellationToken).ConfigureAwait(false);
    }
}
