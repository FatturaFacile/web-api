// <copyright file="ListCustomerCreditLimitsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="ListCustomerCreditLimitsQuery"/> (Laravel "CreditLimitService::history").
/// </summary>
/// <param name="customers">The customer lookup.</param>
/// <param name="catalog">The limits and overrides catalog.</param>
public sealed class ListCustomerCreditLimitsQueryHandler(CreditCustomerLookup customers, CreditLimitCatalog catalog)
    : IRequestHandler<ListCustomerCreditLimitsQuery, IReadOnlyList<CreditLimitDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CreditLimitDto>> Handle(ListCustomerCreditLimitsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.CustomerId, cancellationToken);
    }

    private async Task<IReadOnlyList<CreditLimitDto>> HandleCoreAsync(Guid customerId, CancellationToken cancellationToken)
    {
        await customers.EnsureAsync(customerId, cancellationToken).ConfigureAwait(false);
        var history = await catalog.HistoryAsync(customerId, cancellationToken).ConfigureAwait(false);
        return [.. history.Select(ReceivableProjection.ToDto)];
    }
}
