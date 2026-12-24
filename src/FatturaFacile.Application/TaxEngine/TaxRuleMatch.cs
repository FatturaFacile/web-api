// <copyright file="TaxRuleMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The rule the matrix selected and the trace of the rules looked at.</summary>
/// <param name="Rule">The rule.</param>
/// <param name="Trace">The trace.</param>
public sealed record TaxRuleMatch(TaxEngineRule Rule, IReadOnlyList<TaxTraceStepDto> Trace);
