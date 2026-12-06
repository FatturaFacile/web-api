// <copyright file="CancelBillingPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Handles <see cref="CancelBillingPlanCommand"/>: only an active plan can be cancelled.
/// </summary>
/// <param name="plans">The billing plan repository.</param>
/// <param name="items">The billing plan item repository.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelBillingPlanCommandHandler(
    IRepository<BillingSchedule> plans,
    IRepository<BillingScheduleItem> items,
    BillingPlanAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelBillingPlanCommand, BillingPlanDto>
{
    /// <inheritdoc />
    public Task<BillingPlanDto> Handle(CancelBillingPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BillingPlanDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BillingSchedule), id);
        if (!string.Equals(plan.Status, BillingPlanStatuses.Active, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("status", "The billing plan is not active.");
        }

        var rows = await items.ListAsync(i => i.BillingScheduleId == id, cancellationToken).ConfigureAwait(false);
        foreach (var item in rows)
        {
            item.Cancel();
            items.Update(item);
        }

        plan.Cancel();
        plans.Update(plan);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Assemble(plan, rows);
    }
}
