// <copyright file="CreateItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Creates an item.</summary>
public sealed record CreateItemCommand : ItemFields, ICommand<ItemDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> ItemCode { get; init; }
}
