// <copyright file="GroupAccountDescription.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>How a group account is shown in the statements.</summary>
/// <param name="Nature">The nature.</param>
/// <param name="Section">The statement section.</param>
/// <param name="CashFlowClass">The cash flow class; null for the result accounts.</param>
/// <param name="LabelKey">The translation key; null for an account outside the chart.</param>
public sealed record GroupAccountDescription(string Nature, string Section, string? CashFlowClass, string? LabelKey);
