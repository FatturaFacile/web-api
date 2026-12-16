// <copyright file="GetRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Gets one apportionment run with the trace of its steps and allocations.</summary>
/// <param name="Id">The run.</param>
public sealed record GetRunQuery(Guid Id) : IQuery<RunDto>;
