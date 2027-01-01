// <copyright file="CreateRtiPortalPickupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Records a pickup request from the portal.</summary>
/// <param name="Token">The token.</param>
/// <param name="Input">The input.</param>
public sealed record CreateRtiPortalPickupCommand(string Token, RtiPickupInput Input) : ICommand<RtiPickupDto>, ITransactionalRequest;
