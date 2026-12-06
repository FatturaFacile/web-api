// <copyright file="GetBillingPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Handles <see cref="GetBillingPlanQuery"/>.
/// </summary>
/// <param name="plans">The billing plan repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetBillingPlanQueryHandler(IRepository<BillingSchedule> plans, BillingPlanAssembler assembler)
    : IRequestHandler<GetBillingPlanQuery, BillingPlanDto>
{
    /// <inheritdoc />
    public Task<BillingPlanDto> Handle(GetBillingPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BillingPlanDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BillingSchedule), id);
        return await assembler.AssembleAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
