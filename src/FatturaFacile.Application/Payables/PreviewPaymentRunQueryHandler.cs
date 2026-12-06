// <copyright file="PreviewPaymentRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Works out what a payment run would contain, without saving it (Laravel "PaymentRunService::preview").
/// </summary>
/// <param name="planner">The batch planner.</param>
public sealed class PreviewPaymentRunQueryHandler(PayableBatchPlanner planner)
    : IRequestHandler<PreviewPaymentRunQuery, PaymentRunPlanDto>
{
    /// <inheritdoc />
    public Task<PaymentRunPlanDto> Handle(PreviewPaymentRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunPlanDto> HandleCoreAsync(PreviewPaymentRunQuery request, CancellationToken cancellationToken)
    {
        var proposal = await planner.ProposeAsync(request.Criteria.ToCriteria(), cancellationToken).ConfigureAwait(false);
        return PaymentRunPresenter.Plan(proposal.Plan);
    }
}
