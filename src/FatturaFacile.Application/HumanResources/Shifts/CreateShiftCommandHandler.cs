// <copyright file="CreateShiftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="CreateShiftCommand"/>.</summary>
/// <param name="writer">The shift writer.</param>
public sealed class CreateShiftCommandHandler(ShiftWriter writer) : IRequestHandler<CreateShiftCommand, ShiftDto>
{
    /// <inheritdoc/>
    public Task<ShiftDto> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SaveAsync(new Shift(), request, creating: true, cancellationToken);
    }
}
