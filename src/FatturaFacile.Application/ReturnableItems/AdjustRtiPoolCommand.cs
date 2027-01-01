// <copyright file="AdjustRtiPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Reconciles a pool balance.</summary>
public sealed record AdjustRtiPoolCommand(RtiAdjustInput Input) : ICommand<RtiMovementDto>, ITransactionalRequest;
