// <copyright file="DeclareRtiLostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Declares containers lost and prepares the buyout.</summary>
/// <param name="Input">The input.</param>
public sealed record DeclareRtiLostCommand(RtiMovementInput Input) : ICommand<RtiLostResultDto>, ITransactionalRequest;
