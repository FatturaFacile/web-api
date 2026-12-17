// <copyright file="RecordCostCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="RecordCostCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="projects">The projects.</param>
/// <param name="costing">The costing.</param>
/// <param name="reader">The reader.</param>
public sealed class RecordCostCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    ProjectCosting costing,
    CostEntryReader reader) : IRequestHandler<RecordCostCommand, CostEntryDto>
{
    /// <inheritdoc/>
    public Task<CostEntryDto> Handle(RecordCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CostEntryDto> HandleCoreAsync(RecordCostCommand request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var quantity = request.Quantity.Value!.Value;
        var unit = request.UnitCost.Value!.Value;
        var booking = new CostBooking
        {
            Category = request.CostCategory.Value!,
            SourceType = request.CostSourceType.Value!,
            SourceId = request.CostSourceId.Value!.Value,
            Description = request.Description.Value,
            Quantity = quantity,
            UnitCost = unit,
            TotalCost = request.TotalCost.Value ?? (quantity * unit),
            IncurredDate = request.IncurredDate.Value!.Value,
            PhaseId = request.PhaseId.Value,
            TaskId = request.TaskId.Value,
            Uom = request.Uom.Value ?? "PCE",
            IsBillable = request.IsBillable.Value ?? true,
            Allocations = request.Allocations.Select(a => (a.TaskId.Value!.Value, a.Percentage.Value!.Value)).ToList(),
        };
        var entry = await costing.RecordAsync(project, booking, cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(entry, cancellationToken).ConfigureAwait(false);
    }
}
