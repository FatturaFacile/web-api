// <copyright file="ResolvedPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>A policy with its levels.</summary>
/// <param name="Policy">The policy.</param>
/// <param name="Levels">The levels, from the lowest.</param>
public sealed record ResolvedPolicy(DunningPolicy Policy, IReadOnlyList<DunningPolicyLevel> Levels);
