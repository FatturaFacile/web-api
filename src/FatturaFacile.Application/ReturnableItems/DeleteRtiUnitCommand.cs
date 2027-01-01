// <copyright file="DeleteRtiUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Deletes a unit without history.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteRtiUnitCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
