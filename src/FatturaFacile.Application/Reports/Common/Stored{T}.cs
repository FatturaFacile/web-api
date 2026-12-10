// <copyright file="Stored{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// A value that was read from the database, or the defaults that stand in for a missing one.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
/// <param name="Value">The value (not tracked).</param>
/// <param name="Saved">Whether the value is stored.</param>
public sealed record Stored<T>(T Value, bool Saved)
    where T : class;
