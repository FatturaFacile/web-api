// <copyright file="MalformedInputSweep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>
/// Sends every route of one partition empty, mistyped and unknown input: the API must reject or ignore it, never fail with
/// an unhandled error. The routes are split over several classes so that they spread over the CI shards.
/// </summary>
/// <param name="factory">The API host.</param>
public abstract class MalformedInputSweep(ApiFactory factory)
{
    protected const int Partitions = 4;

    private const string BlankQuery = "?from=&to=&as_of=&date=&status=&type=&currency=&search=&year=&page=0&per_page=0";

    private const string JunkQuery = "?from=x&to=x&as_of=x&date=x&status=x&type=x&currency=x&year=x&page=x&per_page=x";

    /// <summary>Routes that end or restrict the session the sweep signs in with: every later request would be refused.</summary>
    private static readonly string[] SessionRoutes = ["/auth/", "logout", "revoke", "deactivate", "suspend", "erase", "anonym"];

    private static readonly string?[] Bodies = [null, "{}", "[]", /*lang=json,strict*/ """{"id":1,"name":2,"code":true,"date":"x","amount":"x","lines":{},"items":"x","status":3}"""];

    protected async Task SweepAsync(int partition)
    {
        using var owner = await SweepClient.OwnerAsync(factory, string.Create(CultureInfo.InvariantCulture, $"sweep{partition}"));
        var routes = ApiRouteCatalog.Read(factory.Services)
            .Where(r => !SessionRoutes.Any(s => r.Pattern.Contains(s, StringComparison.OrdinalIgnoreCase)))
            .Where((_, index) => index % Partitions == partition)
            .ToList();
        var failures = new List<string>();

        foreach (var route in routes)
        {
            if (string.Equals(route.Method, "GET", StringComparison.Ordinal))
            {
                Add(failures, await SweepClient.SendAsync(owner, route));
                Add(failures, await SweepClient.SendAsync(owner, route, BlankQuery));
                Add(failures, await SweepClient.SendAsync(owner, route, JunkQuery));
            }
            else if (string.Equals(route.Method, "DELETE", StringComparison.Ordinal))
            {
                Add(failures, await SweepClient.SendAsync(owner, route));
            }
            else
            {
                foreach (var body in Bodies)
                {
                    Add(failures, await SweepClient.SendAsync(owner, route, json: body));
                }
            }
        }

        Assert.NotEmpty(routes);
        Assert.True(failures.Count == 0, string.Join('\n', failures));
    }

    private static void Add(List<string> failures, string? failure)
    {
        if (failure is not null)
        {
            failures.Add(failure);
        }
    }
}
