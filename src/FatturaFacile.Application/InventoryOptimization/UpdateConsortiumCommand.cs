// <copyright file="UpdateConsortiumCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The update consortium command.</summary>
public sealed record UpdateConsortiumCommand : ICommand<ConsortiumDto>, ITransactionalRequest
{
    /// <summary>Gets or initializes the gets or sets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the gets or sets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets or initializes the gets or sets the supplier id.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets or initializes the gets or sets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets or initializes the gets or sets the allocation method.</summary>
    public string? AllocationMethod { get; init; }

    /// <summary>Gets or initializes the gets or sets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets or initializes the gets or sets the notes.</summary>
    public string? Notes { get; init; }
}
