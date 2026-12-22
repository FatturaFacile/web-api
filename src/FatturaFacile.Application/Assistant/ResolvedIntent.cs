// <copyright file="ResolvedIntent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Immutable data carrier for a resolved assistant intent.
/// </summary>
/// <param name="QueryKey">The matched catalogue query key.</param>
/// <param name="Parameters">The raw parameter values before catalogue validation.</param>
public sealed record ResolvedIntent(string QueryKey, IReadOnlyDictionary<string, object?> Parameters);
