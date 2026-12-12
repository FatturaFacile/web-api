// <copyright file="AdrViolation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// An incompatible pair of the mixed loading check.
/// </summary>
/// <param name="UnNumberA">The UN number of the first goods.</param>
/// <param name="UnNumberB">The UN number of the second goods.</param>
/// <param name="ClassA">The class of the first goods.</param>
/// <param name="ClassB">The class of the second goods.</param>
/// <param name="Rule">The rule, "prohibited" when the goods must not be loaded together.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="Reason">The reason.</param>
public sealed record AdrViolation(string UnNumberA, string UnNumberB, string ClassA, string ClassB, string Rule, string ReasonCode, string Reason);
