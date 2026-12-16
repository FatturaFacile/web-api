// <copyright file="TransitionPaymentPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Handles <see cref="TransitionPaymentPlanCommand"/>.</summary>
/// <param name="plans">The payment plans.</param>
/// <param name="reader">The payment plan reader.</param>
/// <param name="history">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionPaymentPlanCommandHandler(IRepository<DunningPaymentPlan> plans, PaymentPlanReader reader, DunningHistory history, IUnitOfWork unitOfWork)
    : IRequestHandler<TransitionPaymentPlanCommand, PaymentPlanDto>
{
    /// <inheritdoc/>
    public Task<PaymentPlanDto> Handle(TransitionPaymentPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentPlanDto> HandleCoreAsync(TransitionPaymentPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(plan.Status, DunningPlanStatuses.Active, StringComparison.Ordinal))
        {
            throw DebtLegalErrors.PlanNotActive();
        }

        plan.Status = request.Status;
        plans.Update(plan);
        await history
            .RecordAsync(new DunningHistoryEntry(plan.CustomerId, "plan_" + request.Status, "payment_plan", plan.Id, Level: null, plan.TotalAmount, plan.Currency, Payload: null), cancellationToken)
            .ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
