// <copyright file="RecordImpairmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="RecordImpairmentCommand"/>.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="nodes">The entities.</param>
/// <param name="views">The perimeters.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecordImpairmentCommandHandler(IRepository<GoodwillSchedule> schedules, IRepository<OwnershipNode> nodes, PerimeterViews views, PerimeterAuditor auditor, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<RecordImpairmentCommand, ImpairmentDto>
{
    /// <inheritdoc/>
    public Task<ImpairmentDto> Handle(RecordImpairmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ImpairmentDto> HandleCoreAsync(RecordImpairmentCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireOpenAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var node = await nodes.GetByIdAsync(request.NodeId, cancellationToken).ConfigureAwait(false) ?? throw GroupConsolidationErrors.NodeNotFound();
        if (node.PerimeterId != perimeter.Id || node.ParentNodeId is null)
        {
            throw GroupConsolidationErrors.NodeNotSubsidiary();
        }

        var amount = GroupMath.Round(request.Amount ?? 0m);
        if (amount <= 0m)
        {
            throw GroupConsolidationErrors.ImpairmentAmountInvalid();
        }

        var year = request.FiscalYear ?? perimeter.FiscalYear;
        if (year > perimeter.FiscalYear || (node.AcquisitionDate is { } acquired && year < acquired.Year))
        {
            throw GroupConsolidationErrors.ImpairmentYearInvalid();
        }

        var existing = await schedules.ListAsync(s => s.PerimeterId == perimeter.Id && s.NodeId == node.Id && s.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        var row = existing.Count > 0 ? existing[0] : new GoodwillSchedule { PerimeterId = perimeter.Id, NodeId = node.Id, FiscalYear = year, Kind = "pending" };
        row.Impairment = amount;
        row.ImpairmentReason = request.Reason!.Trim();
        if (existing.Count > 0)
        {
            schedules.Update(row);
        }
        else
        {
            await schedules.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        PerimeterViews.Invalidate(perimeter);
        await auditor.RecordAsync(perimeter.Id, "impairment_recorded", new { node_id = node.Id, fiscal_year = year, amount = GroupMath.Text(amount) }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ImpairmentDto>(row);
    }
}
