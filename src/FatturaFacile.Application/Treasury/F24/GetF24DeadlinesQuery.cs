// <copyright file="GetF24DeadlinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Gets the deadlines of a year.</summary>
/// <param name="Year">The year, the current one when left out.</param>
public sealed record GetF24DeadlinesQuery(string? Year) : IQuery<IReadOnlyList<F24DeadlineDto>>;
