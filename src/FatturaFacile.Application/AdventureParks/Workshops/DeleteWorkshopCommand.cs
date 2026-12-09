// <copyright file="DeleteWorkshopCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Deletes a workshop of the company that no booking uses.
/// </summary>
/// <param name="Id">The workshop.</param>
public sealed record DeleteWorkshopCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
