// <copyright file="UnlinkIdentityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Removes the personal account link of the member.</summary>
/// <param name="Platform">The route segment of the platform.</param>
public sealed record UnlinkIdentityCommand(string Platform) : ICommand<bool>;
