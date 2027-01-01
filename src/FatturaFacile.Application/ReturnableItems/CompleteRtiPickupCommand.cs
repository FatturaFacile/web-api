// <copyright file="CompleteRtiPickupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Closes a collected request.</summary>
/// <param name="Id">The identifier.</param>
public sealed record CompleteRtiPickupCommand(Guid Id) : ICommand<RtiPickupDto>, ITransactionalRequest;
