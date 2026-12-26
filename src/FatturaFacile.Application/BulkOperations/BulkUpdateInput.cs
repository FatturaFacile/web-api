// <copyright file="BulkUpdateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The request of a bulk update or its preview.</summary>
public sealed record BulkUpdateInput : BulkSelectionInput
{
    /// <summary>Gets the changes.</summary>
    public IReadOnlyList<BulkUpdateChangeInput>? Changes { get; init; }
}
