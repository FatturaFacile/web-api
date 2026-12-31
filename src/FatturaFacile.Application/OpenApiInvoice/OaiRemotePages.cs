// <copyright file="OaiRemotePages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a remote list page by page.</summary>
public static class OaiRemotePages
{
    /// <summary>The rows of a page.</summary>
    public const int Size = 100;

    /// <summary>Reads every page, up to a limit.</summary>
    /// <param name="gateway">The client.</param>
    /// <param name="target">The target.</param>
    /// <param name="page">Builds the call of a page from the rows to skip and to take.</param>
    /// <param name="maxPages">The most pages read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<JsonObject>> ReadAsync(
        OaiGatewayClient gateway,
        OaiGatewayTarget target,
        Func<int, int, OaiGatewayRequest> page,
        int maxPages,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(gateway);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(page);
        return ReadCoreAsync(gateway, target, page, maxPages, cancellationToken);
    }

    private static async Task<IReadOnlyList<JsonObject>> ReadCoreAsync(
        OaiGatewayClient gateway,
        OaiGatewayTarget target,
        Func<int, int, OaiGatewayRequest> page,
        int maxPages,
        CancellationToken cancellationToken)
    {
        List<JsonObject> rows = [];
        for (var index = 0; index < Math.Max(1, maxPages); index++)
        {
            var reply = await gateway.SendAsync(target, page(index * Size, Size), cancellationToken).ConfigureAwait(false);
            var found = reply.Records();
            rows.AddRange(found);
            if (found.Count < Size)
            {
                break;
            }
        }

        return rows;
    }
}
