// <copyright file="AuditLedgerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Exports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Registers the services of the probative audit ledger.
/// </summary>
public static class AuditLedgerRegistration
{
    /// <summary>
    /// Registers the keyring, the hasher, the writer, the verifier, the reader and the presenter of the audit ledger.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddAuditLedger(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<IAuditKeyring, AuditKeyring>();
        services.TryAddScoped<AuditChainHasher>();
        services.TryAddScoped<AuditChainVerifier>();
        services.TryAddScoped<AuditChainReader>();
        services.TryAddScoped<AuditEntryPresenter>();
        services.TryAddScoped<AuditExportFinder>();
        services.TryAddScoped<IAuditLedger, AuditLedgerWriter>();
        return services;
    }
}
