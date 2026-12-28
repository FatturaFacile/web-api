// <copyright file="CalculateWorkingHoursQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>Handles <see cref="CalculateWorkingHoursQuery"/>.</summary>
public sealed class CalculateWorkingHoursQueryHandler : IRequestHandler<CalculateWorkingHoursQuery, WorkingHoursDto>
{
    /// <inheritdoc/>
    public Task<WorkingHoursDto> Handle(CalculateWorkingHoursQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(WorkingHoursCalculation.Calculate(request.Input));
    }
}
