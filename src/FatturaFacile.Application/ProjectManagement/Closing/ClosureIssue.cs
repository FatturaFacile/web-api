// <copyright file="ClosureIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>Something that prevents the closure of a project or deserves attention.</summary>
/// <param name="Code">The code.</param>
/// <param name="Count">The number of things found; zero for an amount.</param>
/// <param name="Amount">The amount found; zero for a count.</param>
public sealed record ClosureIssue(string Code, int Count, decimal Amount);
