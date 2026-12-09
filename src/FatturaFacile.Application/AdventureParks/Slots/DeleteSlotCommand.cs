// <copyright file="DeleteSlotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Deletes a slot template that has no open booking from today on.
/// </summary>
/// <param name="Id">The slot.</param>
public sealed record DeleteSlotCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
