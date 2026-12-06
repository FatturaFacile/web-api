// <copyright file="ProcurementPeriodPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The period fields of a procurement report (Laravel "ProcurementPeriodRequest"): from, to, comments and dimension, read from
/// the query string and, when sent, from the JSON body (the body wins).
/// </summary>
public sealed class ProcurementPeriodPayload
{
    private readonly JsonFieldReader _reader;

    private ProcurementPeriodPayload(JsonFieldReader reader, ProcurementPeriodInput input)
    {
        _reader = reader;
        Input = input;
    }

    /// <summary>
    /// Gets the period as the client sent it.
    /// </summary>
    public ProcurementPeriodInput Input { get; }

    /// <summary>
    /// Reads the period from the query string and the optional body.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="body">The JSON body, when sent.</param>
    /// <returns>The payload.</returns>
    public static ProcurementPeriodPayload Parse(IQueryCollection query, JsonElement? body)
    {
        ArgumentNullException.ThrowIfNull(query);
        var merged = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var pair in query)
        {
            merged[pair.Key] = JsonSerializer.SerializeToElement(pair.Value.LastOrDefault());
        }

        if (body is { ValueKind: JsonValueKind.Object } json)
        {
            foreach (var (name, value) in json.Deserialize<Dictionary<string, JsonElement>>() ?? [with(StringComparer.Ordinal)])
            {
                merged[name] = value;
            }
        }

        var source = JsonSerializer.SerializeToElement(merged);
        var reader = new JsonFieldReader();
        var input = new ProcurementPeriodInput
        {
            From = reader.ReadString(source, "from"),
            To = reader.ReadString(source, "to"),
            Comments = reader.ReadString(source, "comments"),
            Dimension = reader.ReadString(source, "dimension"),
        };
        return new ProcurementPeriodPayload(reader, input);
    }

    /// <summary>
    /// Builds a request once the types and the rules are checked.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="build">Builds the request from the period.</param>
    /// <param name="validator">The request validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    public Task<T> EnsureAsync<T>(Func<ProcurementPeriodInput, T> build, IValidator<T> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(build);
        return _reader.EnsureTypesAsync(build(Input), validator, cancellationToken);
    }
}
