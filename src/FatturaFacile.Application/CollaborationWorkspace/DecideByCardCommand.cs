// <copyright file="DecideByCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Records the decision a card click asks for.</summary>
/// <param name="Click">The click.</param>
public sealed record DecideByCardCommand(CardActionRequest Click) : IRequest<CardActionResult>, ITransactionalRequest;
