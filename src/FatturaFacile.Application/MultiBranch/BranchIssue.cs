// <copyright file="BranchIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A registry rule broken by a field of a branch.</summary>
/// <param name="Field">The request field.</param>
/// <param name="Code">The error code.</param>
/// <param name="Message">The English message.</param>
public sealed record BranchIssue(string Field, string Code, string Message);
