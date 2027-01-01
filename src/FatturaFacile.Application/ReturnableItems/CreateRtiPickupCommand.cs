// <copyright file="CreateRtiPickupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Records a pickup request from the office.</summary>
/// <param name="Input">The input.</param>
public sealed record CreateRtiPickupCommand(RtiPickupInput Input) : ICommand<RtiPickupDto>, ITransactionalRequest;
