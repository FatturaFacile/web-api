// <copyright file="PaymentPlanReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Loads payment plans for the API with the name of their customer.</summary>
/// <param name="plans">The payment plans.</param>
/// <param name="names">The customer names.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PaymentPlanReader(IRepository<DunningPaymentPlan> plans, CustomerNameLookup names, IMapper mapper)
{
    /// <summary>Loads a payment plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan entity.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The plan does not exist.</exception>
    public async Task<DunningPaymentPlan> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DebtLegalErrors.PlanNotFound();

    /// <summary>Presents payment plans, in the order given.</summary>
    /// <param name="rows">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plans for the API.</returns>
    public Task<IReadOnlyList<PaymentPlanDto>> PresentAsync(IReadOnlyList<DunningPaymentPlan> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents one payment plan.</summary>
    /// <param name="row">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan for the API.</returns>
    public async Task<PaymentPlanDto> PresentAsync(DunningPaymentPlan row, CancellationToken cancellationToken)
    {
        var presented = await PresentAsync([row], cancellationToken).ConfigureAwait(false);
        return presented[0];
    }

    private async Task<IReadOnlyList<PaymentPlanDto>> PresentCoreAsync(IReadOnlyList<DunningPaymentPlan> rows, CancellationToken cancellationToken)
    {
        var found = await names.NamesAsync(rows.Select(r => r.CustomerId), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => mapper.Map<PaymentPlanDto>(r) with { CustomerName = found.GetValueOrDefault(r.CustomerId) })];
    }
}
