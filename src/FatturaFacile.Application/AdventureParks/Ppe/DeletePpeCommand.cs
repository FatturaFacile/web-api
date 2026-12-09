// <copyright file="DeletePpeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Deletes an item that is not out with a visitor.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record DeletePpeCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
