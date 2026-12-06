// <copyright file="GetReceivablesCreditStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="GetReceivablesCreditStatusQuery"/> (Laravel "CreditLimitService::status").
/// </summary>
/// <param name="customers">The customer lookup.</param>
/// <param name="reader">The credit status reader.</param>
public sealed class GetReceivablesCreditStatusQueryHandler(CreditCustomerLookup customers, CreditStatusReader reader)
    : IRequestHandler<GetReceivablesCreditStatusQuery, CustomerCreditStatusDto>
{
    /// <inheritdoc/>
    public Task<CustomerCreditStatusDto> Handle(GetReceivablesCreditStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.CustomerId, cancellationToken);
    }

    private async Task<CustomerCreditStatusDto> HandleCoreAsync(Guid customerId, CancellationToken cancellationToken)
    {
        await customers.EnsureAsync(customerId, cancellationToken).ConfigureAwait(false);
        return await reader.StatusAsync(customerId, cancellationToken).ConfigureAwait(false);
    }
}
