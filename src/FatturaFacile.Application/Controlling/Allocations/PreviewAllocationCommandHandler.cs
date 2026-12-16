// <copyright file="PreviewAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Handles <see cref="PreviewAllocationCommand"/>.</summary>
/// <param name="planner">The planner.</param>
public sealed class PreviewAllocationCommandHandler(AllocationPlanner planner) : IRequestHandler<PreviewAllocationCommand, AllocationPreviewDto>
{
    /// <inheritdoc/>
    public Task<AllocationPreviewDto> Handle(PreviewAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return planner.PlanAsync(request.FiscalYear.Value!.Value, request.FiscalMonth.Value!.Value, cancellationToken);
    }
}
