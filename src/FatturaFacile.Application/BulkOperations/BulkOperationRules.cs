// <copyright file="BulkOperationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The state rules of operations.</summary>
public static class BulkOperationRules
{
    private static readonly string[] Reversible = [BulkOperationTypes.Import, BulkOperationTypes.BulkUpdate];

    /// <summary>Tells whether an operation can be undone.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>The answer.</returns>
    public static bool CanRollback(BulkOperation operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        return Reversible.Contains(operation.Type, StringComparer.Ordinal)
            && string.Equals(operation.Status, BulkOperationStatuses.Completed, StringComparison.Ordinal)
            && operation.SuccessRows > 0
            && operation.RolledBackAt is null;
    }
}
