// <copyright file="UpdateShiftTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="UpdateShiftTypeCommand"/>: a shared type is read-only and the save refuses it.</summary>
/// <param name="types">The shift types.</param>
/// <param name="writer">The shift type writer.</param>
public sealed class UpdateShiftTypeCommandHandler(IRepository<ShiftType> types, ShiftTypeWriter writer) : IRequestHandler<UpdateShiftTypeCommand, ShiftTypeDto>
{
    /// <inheritdoc/>
    public Task<ShiftTypeDto> Handle(UpdateShiftTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftTypeDto> HandleCoreAsync(UpdateShiftTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await types.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShiftErrors.ShiftTypeNotFound();
        return await writer.SaveAsync(type, request, creating: false, cancellationToken).ConfigureAwait(false);
    }
}
