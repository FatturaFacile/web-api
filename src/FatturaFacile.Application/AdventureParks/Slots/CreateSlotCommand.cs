// <copyright file="CreateSlotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Creates a slot template; without a wristband colour it gets the next colour of the palette that no other slot uses.
/// </summary>
public sealed record CreateSlotCommand : SlotFields, ICommand<SlotDto>, ITransactionalRequest;
