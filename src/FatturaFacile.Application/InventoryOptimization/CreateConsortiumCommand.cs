// <copyright file="CreateConsortiumCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The create consortium command.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AllocationMethod">The allocation method.</param>
/// <param name="Notes">The notes.</param>
public sealed record CreateConsortiumCommand(string? Code, string? Name, Guid? SupplierId, string? Currency, string? AllocationMethod, string? Notes)
    : ICommand<ConsortiumDto>, ITransactionalRequest;
