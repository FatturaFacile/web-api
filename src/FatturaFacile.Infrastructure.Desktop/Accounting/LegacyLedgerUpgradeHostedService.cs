// <copyright file="LegacyLedgerUpgradeHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// Runs the <see cref="LegacyLedgerUpgrade"/> when the desktop host starts, so the legacy general ledger rows of an existing database
/// are in the module ledger before the prima nota, the trial balance and the VAT register read it. A failure is logged and does not
/// stop the host: the legacy rows stay where they are and the next start retries.
/// </summary>
/// <param name="upgrade">The legacy ledger upgrade.</param>
/// <param name="logger">The logger.</param>
public sealed partial class LegacyLedgerUpgradeHostedService(LegacyLedgerUpgrade upgrade, ILogger<LegacyLedgerUpgradeHostedService> logger) : IHostedService
{
    /// <inheritdoc/>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed upgrade must not stop the desktop host; it is logged and retried at the next start.")]
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            var results = await upgrade.RunAsync(cancellationToken).ConfigureAwait(false);
            foreach (var (tenantId, result) in results)
            {
                LogTenantUpgraded(logger, tenantId, result.EntriesMigrated, result.Problems.Count);
            }
        }
        catch (Exception exception)
        {
            LogUpgradeFailed(logger, exception);
        }
    }

    /// <inheritdoc/>
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    [LoggerMessage(Level = LogLevel.Information, Message = "Legacy ledger upgrade of tenant {TenantId}: {Migrated} entries migrated, {Problems} not migrated.")]
    private static partial void LogTenantUpgraded(ILogger logger, Guid tenantId, int migrated, int problems);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The legacy ledger upgrade failed; it is retried at the next start.")]
    private static partial void LogUpgradeFailed(ILogger logger, Exception exception);
}
