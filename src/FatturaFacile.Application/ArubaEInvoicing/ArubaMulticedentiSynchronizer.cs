// <copyright file="ArubaMulticedentiSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Aligns the companies of the Aruba account with the rows kept for the company.</summary>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="multicedenti">The companies of the account.</param>
/// <param name="clock">The clock.</param>
public sealed class ArubaMulticedentiSynchronizer(IArubaGateway gateway, IRepository<ArubaMulticedente> multicedenti, IDateTimeProvider clock)
{
    /// <summary>Reads the companies of the account and stores them; the caller saves.</summary>
    /// <param name="account">The credentials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies Aruba listed.</returns>
    public Task<IReadOnlyList<ArubaMulticedente>> SyncAsync(ArubaAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return SyncCoreAsync(account, cancellationToken);
    }

    /// <summary>Aligns one company with Aruba, which may no longer list it; the caller saves.</summary>
    /// <param name="row">The company.</param>
    /// <param name="account">The credentials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the company is aligned.</returns>
    public Task RefreshAsync(ArubaMulticedente row, ArubaAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(account);
        return RefreshCoreAsync(row, account, cancellationToken);
    }

    private static void Apply(ArubaMulticedente row, ArubaRemoteMulticedente remote, DateTime now)
    {
        row.CountryCode = remote.CountryCode;
        row.VatCode = remote.VatCode;
        row.Description = remote.Description;
        row.Status = remote.Status;
        row.UsedSpaceKb = remote.UsedSpaceKb;
        row.ArubaCreatedAt = remote.CreatedAt;
        row.SyncedAt = now;
    }

    private async Task<IReadOnlyList<ArubaMulticedente>> SyncCoreAsync(ArubaAccount account, CancellationToken cancellationToken)
    {
        var remote = await gateway.ListMulticedentiAsync(account, cancellationToken).ConfigureAwait(false);
        var known = (await multicedenti.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(row => row.ArubaId, StringComparer.Ordinal);
        var now = clock.UtcNow;
        var rows = new List<ArubaMulticedente>();
        foreach (var item in remote)
        {
            if (known.TryGetValue(item.Id, out var row))
            {
                Apply(row, item, now);
                multicedenti.Update(row);
            }
            else
            {
                row = new ArubaMulticedente { ArubaId = item.Id };
                Apply(row, item, now);
                await multicedenti.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }

            rows.Add(row);
        }

        return rows;
    }

    private async Task RefreshCoreAsync(ArubaMulticedente row, ArubaAccount account, CancellationToken cancellationToken)
    {
        var remote = await gateway.ListMulticedentiAsync(account, cancellationToken).ConfigureAwait(false);
        if (remote.FirstOrDefault(item => string.Equals(item.Id, row.ArubaId, StringComparison.Ordinal)) is { } found)
        {
            Apply(row, found, clock.UtcNow);
            multicedenti.Update(row);
        }
    }
}
