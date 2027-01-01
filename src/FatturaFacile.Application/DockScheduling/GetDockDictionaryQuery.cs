// <copyright file="GetDockDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dock dictionary.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="Scope">The scope.</param>
public sealed record GetDockDictionaryQuery(string? Locale, string? Scope) : IQuery<DockPublicDictionaryDto>;
