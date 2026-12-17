// <copyright file="GetPlmDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Dictionary;

/// <summary>Reads the PLM dictionary.</summary>
/// <param name="Locale">The wanted locale, the one of the request when empty.</param>
public sealed record GetPlmDictionaryQuery(string? Locale) : IQuery<PlmDictionaryDto>;
