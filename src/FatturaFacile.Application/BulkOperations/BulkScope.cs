// <copyright file="BulkScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The companies and branches an operation was limited to; null means unrestricted.</summary>
/// <param name="Companies">The companies.</param>
/// <param name="Branches">The branches.</param>
public sealed record BulkScope(IReadOnlyList<Guid>? Companies = null, IReadOnlyList<Guid>? Branches = null);
