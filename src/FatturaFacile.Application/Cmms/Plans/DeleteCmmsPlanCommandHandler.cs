// <copyright file="DeleteCmmsPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="DeleteCmmsPlanCommand"/>.</summary>
/// <param name="book">The plan reader.</param>
/// <param name="plans">The plans.</param>
/// <param name="details">The CMMS plan details.</param>
/// <param name="tasks">The checklist steps.</param>
/// <param name="parts">The planned parts.</param>
/// <param name="orders">The work orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCmmsPlanCommandHandler(
    CmmsPlanBook book,
    IRepository<MaintenancePlan> plans,
    IRepository<CmmsPlanDetail> details,
    IRepository<CmmsPlanTask> tasks,
    IRepository<CmmsPlanPart> parts,
    IRepository<MaintenanceWorkOrder> orders,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteCmmsPlanCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCmmsPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCmmsPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = plan.Id;
        var open = MaintenanceStatuses.Open;
        if (await orders.AnyAsync(x => x.PlanId == id && open.Contains(x.Status), cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.PlanHasOpenWorkOrder();
        }

        foreach (var detail in await details.ListAsync(x => x.PlanId == id, cancellationToken).ConfigureAwait(false))
        {
            details.Remove(detail);
        }

        foreach (var task in await book.TasksAsync(id, cancellationToken).ConfigureAwait(false))
        {
            tasks.Remove(task);
        }

        foreach (var part in await book.PartsAsync(id, cancellationToken).ConfigureAwait(false))
        {
            parts.Remove(part);
        }

        // The code is unique in the database, deleted rows included: it is freed for a new plan.
        var suffix = "~" + id.ToString("N")[^12..];
        plan.PlanCode = string.Concat(plan.PlanCode.AsSpan(0, Math.Min(plan.PlanCode.Length, 60 - suffix.Length)), suffix);
        plans.Update(plan);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        plans.Remove(plan);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
