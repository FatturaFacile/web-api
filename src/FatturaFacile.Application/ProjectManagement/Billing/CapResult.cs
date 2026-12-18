// <copyright file="CapResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The outcome of applying the billing cap to the lines of a draft.</summary>
/// <param name="Billed">The amount billed of every line, in order (possibly zero).</param>
/// <param name="CappedOut">The amount lost to the cap.</param>
public sealed record CapResult(IReadOnlyList<decimal> Billed, decimal CappedOut);
