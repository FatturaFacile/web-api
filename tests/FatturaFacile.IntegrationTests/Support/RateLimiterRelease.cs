// <copyright file="RateLimiterRelease.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Releases the limiters of the ASP.NET rate limiting middleware, which never disposes them. Their timers keep a disposed
/// host, about 100 MB, reachable for as long as the process runs: hundreds of hosts exhausted the memory of the CI runner.
/// </summary>
internal sealed class RateLimiterRelease : IStartupFilter, IDisposable
{
    private const string Middleware = "Microsoft.AspNetCore.RateLimiting.RateLimitingMiddleware";

    private readonly List<RequestDelegate> _pipelines = [];

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        // The first middleware is handed the rest of the pipeline, which is where the limiting middleware is
        app.Use(rest =>
        {
            lock (_pipelines)
            {
                _pipelines.Add(rest);
            }

            return rest;
        });
        next(app);
    };

    public void Dispose()
    {
        lock (_pipelines)
        {
            foreach (var limiter in _pipelines.SelectMany(LimitersOf).ToList())
            {
                limiter.Dispose();
            }

            _pipelines.Clear();
        }
    }

    /// <summary>Follows the delegates of a pipeline to the limiting middleware.</summary>
    /// <param name="pipeline">The pipeline.</param>
    /// <returns>Its limiters.</returns>
    private static IEnumerable<PartitionedRateLimiter<HttpContext>> LimitersOf(RequestDelegate pipeline)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var pending = new Stack<object>();
        pending.Push(pipeline);
        while (pending.TryPop(out var item))
        {
            if (!seen.Add(item))
            {
                continue;
            }

            if (item is Delegate next)
            {
                if (next.Target is { } target)
                {
                    pending.Push(target);
                }

                continue;
            }

            if (item is object[] items)
            {
                foreach (var element in items.OfType<object>())
                {
                    pending.Push(element);
                }

                continue;
            }

            var type = item.GetType();
            var limiting = string.Equals(type.FullName, Middleware, StringComparison.Ordinal);

            // A closure holds the middleware it calls; a middleware holds the next one as a delegate
            var closure = type.Name.Contains("<>", StringComparison.Ordinal) || string.Equals(type.Name, "Closure", StringComparison.Ordinal);
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                var value = field.GetValue(item);
                if (limiting && value is PartitionedRateLimiter<HttpContext> limiter)
                {
                    yield return limiter;
                }
                else if (value is Delegate || (closure && value is not null && !field.FieldType.IsValueType))
                {
                    pending.Push(value);
                }
            }
        }
    }
}
