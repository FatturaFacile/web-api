// <copyright file="GetCustomerCreditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="GetCustomerCreditQuery"/>: the profile is re-evaluated (and created when missing) before it is returned.
/// </summary>
/// <param name="customers">The customer lookup.</param>
/// <param name="evaluator">The customer credit evaluator.</param>
public sealed class GetCustomerCreditQueryHandler(CreditCustomerLookup customers, CustomerCreditEvaluator evaluator)
    : IRequestHandler<GetCustomerCreditQuery, CustomerCreditProfileDto>
{
    /// <inheritdoc/>
    public Task<CustomerCreditProfileDto> Handle(GetCustomerCreditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.CustomerId, cancellationToken);
    }

    private async Task<CustomerCreditProfileDto> HandleCoreAsync(Guid customerId, CancellationToken cancellationToken)
    {
        await customers.EnsureAsync(customerId, cancellationToken).ConfigureAwait(false);
        var profile = await evaluator.EvaluateAsync(customerId, excludeOrderId: null, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(profile);
    }
}
