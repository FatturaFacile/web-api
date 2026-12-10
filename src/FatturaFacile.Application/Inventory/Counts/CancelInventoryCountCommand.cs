// <copyright file="CancelInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Cancels a count in progress (owner or admin): nothing is posted and the stock freeze of the session ends.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record CancelInventoryCountCommand(Guid Id) : ICommand<InventoryCountSessionDto>, ITransactionalRequest;
