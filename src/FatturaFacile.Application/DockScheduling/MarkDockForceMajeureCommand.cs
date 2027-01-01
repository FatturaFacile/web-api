// <copyright file="MarkDockForceMajeureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to mark dock force majeure.</summary>
/// <param name="Id">The id.</param>
/// <param name="Reason">The reason.</param>
public sealed record MarkDockForceMajeureCommand(Guid Id, string? Reason) : ICommand<DockYardCardDto>, ITransactionalRequest;
