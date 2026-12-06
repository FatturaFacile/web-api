// <copyright file="SaveProvisionRatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Stores the provision rates of the aging buckets (Laravel "BadDebtProvisionService::saveRates"). The user must manage the
/// credit of the tenant.
/// </summary>
public sealed record SaveProvisionRatesCommand : ICommand<IReadOnlyDictionary<string, string>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the rate in percent (0 to 100) by bucket key; the keys that are not aging buckets are ignored.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> Rates { get; init; }
}
