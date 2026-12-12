// <copyright file="TerminalScanRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Runs a scan of a handheld terminal once (the legacy "WarehouseTerminalService::once"). Each scan carries the device and its own
/// id: a terminal that lost the answer can send the same scan again and gets the first answer back with "replayed" true and no second
/// movement. A scan that is refused leaves no trace, so it can be sent again after the fix.
/// </summary>
/// <param name="scans">The scans already applied.</param>
/// <param name="currentUser">The current user.</param>
public sealed class TerminalScanRunner(IRepository<StockTerminalScan> scans, ICurrentUserService currentUser)
{
    /// <summary>
    /// The key of the flag that tells whether the answer is the one of an earlier scan.
    /// </summary>
    public const string ReplayedKey = "replayed";

    /// <summary>
    /// Applies a scan, or answers with the result of the same scan applied earlier.
    /// </summary>
    /// <param name="operation">The operation, one of the constants of <see cref="StockTerminalScan"/>.</param>
    /// <param name="deviceId">The device.</param>
    /// <param name="clientScanId">The id the device gave to the scan.</param>
    /// <param name="payload">The scan as sent, kept for the audit.</param>
    /// <param name="run">The work of the scan, given the id of the scan record; it returns the answer without the "replayed" flag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer, starting with the "replayed" flag.</returns>
    public Task<IReadOnlyDictionary<string, object?>> RunAsync(
        string operation,
        string deviceId,
        string clientScanId,
        IReadOnlyDictionary<string, object?> payload,
        Func<Guid, Task<IReadOnlyDictionary<string, object?>>> run,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(deviceId);
        ArgumentNullException.ThrowIfNull(clientScanId);
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentNullException.ThrowIfNull(run);
        return RunCoreAsync(operation, deviceId, clientScanId, payload, run, cancellationToken);
    }

    private static Dictionary<string, object?> Answer(bool replayed, IEnumerable<KeyValuePair<string, object?>> result)
    {
        var answer = new Dictionary<string, object?>(StringComparer.Ordinal) { [ReplayedKey] = replayed };
        foreach (var (key, value) in result)
        {
            answer[key] = value;
        }

        return answer;
    }

    private async Task<IReadOnlyDictionary<string, object?>> RunCoreAsync(
        string operation,
        string deviceId,
        string clientScanId,
        IReadOnlyDictionary<string, object?> payload,
        Func<Guid, Task<IReadOnlyDictionary<string, object?>>> run,
        CancellationToken cancellationToken)
    {
        var earlier = (await scans.ListAsync(s => s.DeviceId == deviceId && s.ClientScanId == clientScanId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (earlier is not null)
        {
            var replay = Answer(replayed: true, []);
            if (earlier.ResultJson is { } json && JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) is { } stored)
            {
                foreach (var (key, value) in stored)
                {
                    replay[key] = value;
                }
            }

            return replay;
        }

        var scan = new StockTerminalScan(deviceId, clientScanId, operation, currentUser.UserId, JsonSerializer.Serialize(payload));
        await scans.AddAsync(scan, cancellationToken).ConfigureAwait(false);
        var result = await run(scan.Id).ConfigureAwait(false);
        scan.Complete(JsonSerializer.Serialize(result));
        return Answer(replayed: false, result);
    }
}
