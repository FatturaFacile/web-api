// <copyright file="CounterTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The traffic counted since the previous drain.</summary>
/// <param name="Requests">The requests.</param>
/// <param name="Errors">The 5xx responses.</param>
/// <param name="AuthRequests">The requests of the authentication routes.</param>
/// <param name="AuthErrors">Their 5xx responses.</param>
/// <param name="Buckets">The requests per duration bucket.</param>
/// <param name="SlowQueries">The slow statements.</param>
/// <param name="Since">The start of the period (UTC).</param>
public sealed record CounterTotals(long Requests, long Errors, long AuthRequests, long AuthErrors, IReadOnlyList<long> Buckets, long SlowQueries, DateTime Since);
