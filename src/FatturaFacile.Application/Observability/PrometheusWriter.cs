// <copyright file="PrometheusWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Observability;

/// <summary>Writes the Prometheus text exposition format 0.0.4.</summary>
public sealed class PrometheusWriter
{
    /// <summary>The content type of the format.</summary>
    public const string ContentType = "text/plain; version=0.0.4; charset=utf-8";

    private readonly StringBuilder _text = new();

    /// <summary>Starts a metric family.</summary>
    /// <param name="name">The metric name.</param>
    /// <param name="type">The type: counter, gauge or histogram.</param>
    /// <param name="help">The help text.</param>
    public void Family(string name, string type, string help) =>
        _ = _text.Append("# HELP ").Append(name).Append(' ').Append(help).Append('\n')
            .Append("# TYPE ").Append(name).Append(' ').Append(type).Append('\n');

    /// <summary>Writes one sample.</summary>
    /// <param name="name">The sample name.</param>
    /// <param name="value">The value.</param>
    /// <param name="labels">The labels.</param>
    public void Sample(string name, double value, params (string Name, string Value)[] labels)
    {
        ArgumentNullException.ThrowIfNull(labels);
        _ = _text.Append(name);
        if (labels.Length > 0)
        {
            _ = _text.Append('{').AppendJoin(',', labels.Select(l => l.Name + "=\"" + Escape(l.Value) + "\"")).Append('}');
        }

        _ = _text.Append(' ').Append(value.ToString("0.#########", CultureInfo.InvariantCulture)).Append('\n');
    }

    /// <inheritdoc/>
    public override string ToString() => _text.ToString();

    private static string Escape(string value) => value
        .Replace("\\", "\\\\", StringComparison.Ordinal)
        .Replace("\n", "\\n", StringComparison.Ordinal)
        .Replace("\"", "\\\"", StringComparison.Ordinal);
}
