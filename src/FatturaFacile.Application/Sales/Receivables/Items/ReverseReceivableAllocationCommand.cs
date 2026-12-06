// <copyright file="ReverseReceivableAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reverses an allocation.
/// </summary>
/// <param name="AllocationId">The allocation.</param>
public sealed record ReverseReceivableAllocationCommand(Guid AllocationId) : ICommand<ReceivableAllocationDto>, ITransactionalRequest;
