// <copyright file="DeleteAuthorizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Deletes an authorization without lots or engaged guarantee.
/// </summary>
/// <param name="Id">The authorization.</param>
public sealed record DeleteAuthorizationCommand(Guid Id) : ICommand<bool>;
