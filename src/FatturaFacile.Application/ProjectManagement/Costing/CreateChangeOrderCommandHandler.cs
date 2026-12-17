// <copyright file="CreateChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="CreateChangeOrderCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="projects">The projects.</param>
/// <param name="journal">The journal.</param>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateChangeOrderCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    PrjJournal journal,
    IRepository<PrjChangeOrder> orders,
    IRepository<PrjChangeOrderLine> lines,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateChangeOrderCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(CreateChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(CreateChangeOrderCommand request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        var number = request.OrderNumber.Value!;
        if (await orders.AnyAsync(o => o.ProjectId == project.Id && o.OrderNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw CostingErrors.ChangeNumberUsed();
        }

        var cost = CostFigures.Amount(request.CostImpactAmount.Value!.Value);
        var revenue = CostFigures.Amount(request.RevenueImpactAmount.Value ?? 0m);
        if (request.Lines.Count > 0)
        {
            if (CostFigures.Amount(request.Lines.Sum(l => l.TotalCostDelta.Value!.Value)) != cost)
            {
                throw CostingErrors.CostImpactMismatch();
            }

            var byLine = CostFigures.Amount(request.Lines.Sum(l => l.RevenueDelta.Value ?? 0m));
            if (byLine != 0m && byLine != revenue)
            {
                throw CostingErrors.RevenueImpactMismatch();
            }
        }

        var order = new PrjChangeOrder
        {
            ProjectId = project.Id,
            OrderNumber = number,
            Title = request.Title.Value!,
            ScopeDescription = request.ScopeDescription.Value!,
            CostImpactAmount = cost,
            RevenueImpactAmount = revenue,
            ScheduleImpactDays = request.ScheduleImpactDays.Value ?? 0,
            Status = PrjCostVocabulary.Submitted,
        };
        order.AssignCompany(project.CompanyId);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        var added = new List<PrjChangeOrderLine>();
        foreach (var input in request.Lines)
        {
            var line = new PrjChangeOrderLine
            {
                ChangeOrderId = order.Id,
                CostCategory = input.CostCategory.Value!,
                Description = input.Description.Value!,
                QuantityDelta = CostFigures.Unit(input.QuantityDelta.Value!.Value),
                UnitCostDelta = CostFigures.Unit(input.UnitCostDelta.Value!.Value),
                TotalCostDelta = CostFigures.Amount(input.TotalCostDelta.Value!.Value),
                RevenueDelta = CostFigures.Amount(input.RevenueDelta.Value ?? 0m),
            };
            line.AssignCompany(project.CompanyId);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            added.Add(line);
        }

        await journal.RecordAsync(
            project,
            "change_order_created",
            $"Change order {order.OrderNumber} registered",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["order_number"] = order.OrderNumber, ["status"] = order.Status },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChangeOrderDto>(order) with { Lines = mapper.Map<List<ChangeOrderLineDto>>(added) };
    }
}
