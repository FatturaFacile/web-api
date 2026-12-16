// <copyright file="ListPaymentPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Handles <see cref="ListPaymentPlansQuery"/>.</summary>
/// <param name="plans">The payment plans.</param>
/// <param name="executor">The query executor.</param>
/// <param name="reader">The payment plan reader.</param>
public sealed class ListPaymentPlansQueryHandler(IRepository<DunningPaymentPlan> plans, IQueryExecutor executor, PaymentPlanReader reader)
    : IRequestHandler<ListPaymentPlansQuery, IReadOnlyList<PaymentPlanDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PaymentPlanDto>> Handle(ListPaymentPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PaymentPlanDto>> HandleCoreAsync(ListPaymentPlansQuery request, CancellationToken cancellationToken)
    {
        var query = plans.Query();
        if (DebtFilterRules.Id(request.CustomerId.Value) is { } customer)
        {
            query = query.Where(p => p.CustomerId == customer);
        }

        var rows = await executor.ToListAsync(query.OrderByDescending(p => p.CreatedAt), cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
    }
}
