// <copyright file="DispatchRtiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Sends containers out.</summary>
/// <param name="Input">The input.</param>
public sealed record DispatchRtiCommand(RtiMovementInput Input) : ICommand<IReadOnlyList<RtiMovementDto>>, ITransactionalRequest;
