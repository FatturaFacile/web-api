// <copyright file="IServiceContractLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// Finds the customer service contracts (Laravel "service_contracts") the authoring tools work on. The service management module
/// owns that table and is not ported yet, so the default implementation knows no contract; it is the one place to replace
/// when the module arrives.
/// </summary>
public interface IServiceContractLookup
{
    /// <summary>Checks that a service contract of the active company exists.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the contract exists.</returns>
    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
}
