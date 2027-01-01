// <copyright file="TransferRtiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Moves containers between warehouses.</summary>
/// <param name="Input">The input.</param>
public sealed record TransferRtiCommand(RtiMovementInput Input) : ICommand<IReadOnlyList<RtiMovementDto>>, ITransactionalRequest;
