// <copyright file="CancelRtiPickupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Cancels an open request.</summary>
/// <param name="Id">The identifier.</param>
public sealed record CancelRtiPickupCommand(Guid Id) : ICommand<RtiPickupDto>, ITransactionalRequest;
