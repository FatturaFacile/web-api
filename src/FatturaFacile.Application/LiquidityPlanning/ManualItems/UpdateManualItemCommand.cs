// <copyright file="UpdateManualItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Replaces a manual forecast item.</summary>
public sealed record UpdateManualItemCommand : ManualItemFields, ICommand<ManualItemDto>, ITransactionalRequest
{
    /// <summary>Gets the item.</summary>
    public Guid Id { get; init; }
}
