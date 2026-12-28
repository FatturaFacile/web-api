// <copyright file="MigrationIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>One problem of a row.</summary>
/// <param name="Field">The field.</param>
/// <param name="Value">The rejected value.</param>
/// <param name="Code">The error code.</param>
/// <param name="SuggestedFix">A proposed value.</param>
public sealed record MigrationIssue(string Field, string Value, string Code, string? SuggestedFix = null);
