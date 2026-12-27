// <copyright file="SlowQueryKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The kinds of captured statements.</summary>
public static class SlowQueryKinds
{
    /// <summary>A statement slower than the threshold.</summary>
    public const string Slow = "slow";

    /// <summary>A read repeated many times in one request.</summary>
    public const string NPlusOne = "n_plus_one";
}
