// <copyright file="ReturnRtiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Takes containers back.</summary>
/// <param name="Input">The input.</param>
public sealed record ReturnRtiCommand(RtiMovementInput Input) : ICommand<IReadOnlyList<RtiMovementDto>>, ITransactionalRequest;
