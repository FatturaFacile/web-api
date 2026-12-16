// <copyright file="UpdateHoldingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Changes the master data of a position; the fields that are not sent keep their value.</summary>
public sealed record UpdateHoldingCommand : HoldingFields, ICommand<HoldingDto>, ITransactionalRequest
{
    /// <summary>Gets the position.</summary>
    public Guid Id { get; init; }
}
