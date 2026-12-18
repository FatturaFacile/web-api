// <copyright file="GenerateShiftsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="GenerateShiftsCommand"/>.</summary>
/// <param name="planner">The shift planner.</param>
public sealed class GenerateShiftsCommandHandler(ShiftPlanner planner) : IRequestHandler<GenerateShiftsCommand, ShiftGenerationDto>
{
    /// <inheritdoc/>
    public Task<ShiftGenerationDto> Handle(GenerateShiftsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftGenerationDto> HandleCoreAsync(GenerateShiftsCommand request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Guid>? employees = request.EmployeeIds.Or(fallback: null) is { } ids ? [.. ids.Where(x => x is not null).Select(x => x!.Value).Distinct()] : null;
        var created = await planner.GenerateAsync(request.From.Value!.Value, request.To.Value!.Value, employees, cancellationToken).ConfigureAwait(false);
        return new ShiftGenerationDto { Created = created };
    }
}
