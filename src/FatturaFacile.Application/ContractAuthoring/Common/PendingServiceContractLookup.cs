// <copyright file="PendingServiceContractLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// The service contract lookup until the service management module is ported: no customer contract exists.
/// </summary>
public sealed class PendingServiceContractLookup : IServiceContractLookup
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(false);
}
