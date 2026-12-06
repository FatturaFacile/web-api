// <copyright file="AllocateReceivablesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Records allocations against receivable items in one transaction.
/// </summary>
public sealed record AllocateReceivablesCommand : ICommand<AllocationResultDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the allocations.
    /// </summary>
    public Optional<IReadOnlyList<AllocationLineInput>?> Allocations { get; init; }
}
