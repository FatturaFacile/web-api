// <copyright file="GetRtiPortalDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The texts of the public portal.</summary>
/// <param name="Locale">The locale.</param>
public sealed record GetRtiPortalDictionaryQuery(string? Locale) : IQuery<IReadOnlyDictionary<string, string>>;
