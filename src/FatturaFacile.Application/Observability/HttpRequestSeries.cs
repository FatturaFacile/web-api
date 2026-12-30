// <copyright file="HttpRequestSeries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The requests of one method, route and status since this instance started.</summary>
/// <param name="Method">The method.</param>
/// <param name="Route">The route template.</param>
/// <param name="Status">The status.</param>
/// <param name="Count">The requests.</param>
/// <param name="SumSeconds">Their total duration.</param>
/// <param name="Buckets">Requests per latency bucket, not cumulative.</param>
public sealed record HttpRequestSeries(string Method, string Route, int Status, long Count, double SumSeconds, IReadOnlyList<long> Buckets);
