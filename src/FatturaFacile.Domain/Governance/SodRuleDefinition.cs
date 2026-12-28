// <copyright file="SodRuleDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>A standard segregation of duties rule.</summary>
/// <param name="Code">The code.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="DutiesA">The duties of group A.</param>
/// <param name="DutiesB">The duties of group B.</param>
/// <param name="Severity">The severity.</param>
public sealed record SodRuleDefinition(string Code, string Title, string Description, IReadOnlyList<string> DutiesA, IReadOnlyList<string> DutiesB, string Severity);
