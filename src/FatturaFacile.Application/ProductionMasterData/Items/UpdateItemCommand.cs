// <copyright file="UpdateItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Changes an item.</summary>
public sealed record UpdateItemCommand : ItemFields, ICommand<ItemDto>, ITransactionalRequest
{
    /// <summary>Gets the item.</summary>
    public Guid Id { get; init; }
}
