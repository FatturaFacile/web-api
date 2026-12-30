// <copyright file="QueryProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>
/// The database activity of one unit of work. It flows with the asynchronous context, so that the database interceptor
/// finds it without a dependency on the request.
/// </summary>
/// <param name="slowThresholdMs">The slow statement threshold.</param>
/// <param name="maxCaptures">The most slow statements kept.</param>
public sealed class QueryProfile(int slowThresholdMs, int maxCaptures)
{
    private static readonly AsyncLocal<QueryProfile?> Ambient = new();

    private readonly Lock _gate = new();
    private readonly Dictionary<string, RepeatedStatement> _reads = [with(StringComparer.Ordinal)];
    private readonly List<CapturedStatement> _slow = [];

    /// <summary>Gets or sets the profile of the current flow.</summary>
    public static QueryProfile? Current
    {
        get => Ambient.Value;
        set => Ambient.Value = value;
    }

    /// <summary>Gets the number of commands.</summary>
    public int QueryCount { get; private set; }

    /// <summary>Gets the time spent in the database, in milliseconds.</summary>
    public double DbMs { get; private set; }

    /// <summary>Gets the slow statements.</summary>
    public IReadOnlyList<CapturedStatement> Slow => _slow;

    /// <summary>Records a command; the diagnostics' own tables are ignored.</summary>
    /// <param name="sql">The statement.</param>
    /// <param name="durationMs">The duration.</param>
    /// <param name="provider">The database provider.</param>
    /// <param name="parameters">Reads the parameters; only called for slow statements.</param>
    public void Record(string sql, double durationMs, string? provider, Func<IReadOnlyList<SqlParameterValue>> parameters)
    {
        ArgumentNullException.ThrowIfNull(sql);
        ArgumentNullException.ThrowIfNull(parameters);
        if (sql.Contains("observability_", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var normalized = SqlSanitizer.Normalize(sql);
        var fingerprint = SqlSanitizer.Fingerprint(normalized);
        lock (_gate)
        {
            QueryCount++;
            DbMs += durationMs;
            if (SqlSanitizer.IsSelect(normalized))
            {
                var entry = _reads.GetValueOrDefault(fingerprint) ?? new RepeatedStatement(fingerprint, normalized, 0, 0);
                _reads[fingerprint] = entry with { Count = entry.Count + 1, TotalMs = entry.TotalMs + durationMs };
            }

            if (durationMs >= slowThresholdMs && _slow.Count < maxCaptures)
            {
                _slow.Add(new CapturedStatement(fingerprint, normalized, sql, parameters(), durationMs, provider));
            }
        }
    }

    /// <summary>The reads that were run at least a number of times.</summary>
    /// <param name="threshold">The number of executions.</param>
    /// <returns>The reads.</returns>
    public IReadOnlyList<RepeatedStatement> Repeated(int threshold) => [.. _reads.Values.Where(r => r.Count >= threshold)];
}
