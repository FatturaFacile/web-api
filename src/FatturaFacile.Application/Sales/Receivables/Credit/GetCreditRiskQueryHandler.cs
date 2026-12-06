// <copyright file="GetCreditRiskQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="GetCreditRiskQuery"/>.
/// </summary>
/// <param name="customers">The customer lookup.</param>
/// <param name="assessor">The credit risk assessor.</param>
public sealed class GetCreditRiskQueryHandler(CreditCustomerLookup customers, CreditRiskAssessor assessor)
    : IRequestHandler<GetCreditRiskQuery, CreditRiskDto>
{
    /// <inheritdoc/>
    public Task<CreditRiskDto> Handle(GetCreditRiskQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.CustomerId, cancellationToken);
    }

    private async Task<CreditRiskDto> HandleCoreAsync(Guid customerId, CancellationToken cancellationToken)
    {
        await customers.EnsureAsync(customerId, cancellationToken).ConfigureAwait(false);
        return await assessor.AssessAsync(customerId, cancellationToken).ConfigureAwait(false);
    }
}
