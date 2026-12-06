// <copyright file="UpdateCustomerCreditLimitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Sets the credit limit of the credit profile of a customer ("POST /api/v1/invoicing/customer-credit/limit"); the profile is
/// evaluated again against the new limit.
/// </summary>
public sealed record UpdateCustomerCreditLimitCommand : ICommand<CustomerCreditProfileDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer (required, must exist).
    /// </summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>
    /// Gets the new limit (required, from 0 to 9999999999999 with at most two decimals).
    /// </summary>
    public Optional<decimal?> CreditLimit { get; init; }
}
