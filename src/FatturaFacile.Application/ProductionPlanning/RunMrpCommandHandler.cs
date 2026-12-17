// <copyright file="RunMrpCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="RunMrpCommand"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="plannedOrders">The planned orders.</param>
/// <param name="items">The items.</param>
/// <param name="demand">The demand reader.</param>
/// <param name="planner">The planner.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="sender">The mediator.</param>
public sealed class RunMrpCommandHandler(
    IRepository<ManufacturingMrpRun> runs,
    IRepository<ManufacturingMrpPlannedOrder> plannedOrders,
    IRepository<ManufacturingItem> items,
    MrpDemandReader demand,
    MrpPlanner planner,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    ISender sender) : IRequestHandler<RunMrpCommand, MrpRunDto>
{
    /// <inheritdoc/>
    public Task<MrpRunDto> Handle(RunMrpCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrpRunDto> HandleCoreAsync(RunMrpCommand request, CancellationToken cancellationToken)
    {
        var run = new ManufacturingMrpRun
        {
            RunNumber = ProductionAmounts.Number("MRP", clock.UtcNow),
            RunType = request.RunType.Value ?? "regenerative",
            HorizonStartDate = request.HorizonStartDate.Value!.Value,
            HorizonEndDate = request.HorizonEndDate.Value!.Value,
            ExecutedBy = currentUser.UserId,
            ExecutedAt = clock.UtcNow,
        };

        var open = await plannedOrders.ListAsync(o => o.Status == ManufacturingMrpPlannedOrder.Planned, cancellationToken).ConfigureAwait(false);
        foreach (var order in open)
        {
            order.Status = ManufacturingMrpPlannedOrder.Superseded;
            plannedOrders.Update(order);
        }

        var wanted = (request.ItemIds.Value ?? []).Select(Guid.Parse).ToList();
        var active = await items.ListAsync(i => i.IsActive && (wanted.Count == 0 || wanted.Contains(i.Id)), cancellationToken).ConfigureAwait(false);
        var inputs = new MrpInputs(active.ToDictionary(i => i.Id), run.HorizonStartDate, run.HorizonEndDate);
        await demand.ReadAsync(inputs, cancellationToken).ConfigureAwait(false);
        await planner.PlanAsync(run, inputs, cancellationToken).ConfigureAwait(false);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await sender.Send(new GetMrpRunQuery(run.Id), cancellationToken).ConfigureAwait(false);
    }
}
