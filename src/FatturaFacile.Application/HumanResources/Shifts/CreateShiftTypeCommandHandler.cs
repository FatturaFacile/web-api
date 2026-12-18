// <copyright file="CreateShiftTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="CreateShiftTypeCommand"/>.</summary>
/// <param name="writer">The shift type writer.</param>
public sealed class CreateShiftTypeCommandHandler(ShiftTypeWriter writer) : IRequestHandler<CreateShiftTypeCommand, ShiftTypeDto>
{
    /// <inheritdoc/>
    public Task<ShiftTypeDto> Handle(CreateShiftTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SaveAsync(new ShiftType(), request, creating: true, cancellationToken);
    }
}
