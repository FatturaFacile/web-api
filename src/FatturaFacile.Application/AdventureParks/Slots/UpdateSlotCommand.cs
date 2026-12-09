// <copyright file="UpdateSlotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Changes a slot template; a field that is not sent keeps its value.
/// </summary>
public sealed record UpdateSlotCommand : SlotFields, ICommand<SlotDto>, ITransactionalRequest
{
    /// <summary>Gets the slot.</summary>
    public Guid Id { get; init; }
}
