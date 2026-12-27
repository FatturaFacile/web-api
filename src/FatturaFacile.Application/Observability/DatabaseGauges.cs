// <copyright file="DatabaseGauges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The state of the database.</summary>
/// <param name="Healthy">Whether it answered.</param>
/// <param name="Connections">The open connections, when the engine tells.</param>
/// <param name="MaxConnections">The maximum, when the engine tells.</param>
public sealed record DatabaseGauges(bool Healthy, int? Connections, int? MaxConnections);
