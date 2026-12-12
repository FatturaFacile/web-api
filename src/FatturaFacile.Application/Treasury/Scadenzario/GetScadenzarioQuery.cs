// <copyright file="GetScadenzarioQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>Reads what falls due in a period.</summary>
/// <param name="From">The first day, thirty days ago when left out.</param>
/// <param name="To">The last day, sixty days from now when left out.</param>
/// <param name="Sources">The sources to read, every one when empty.</param>
public sealed record GetScadenzarioQuery(string? From, string? To, IReadOnlyList<string> Sources) : IQuery<ScadenzarioDto>;
