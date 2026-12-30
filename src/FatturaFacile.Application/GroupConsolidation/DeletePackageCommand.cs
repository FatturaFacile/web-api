// <copyright file="DeletePackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Removes the package of an entity.</summary>
/// <param name="NodeId">The entity.</param>
public sealed record DeletePackageCommand(Guid NodeId)
    : ICommand<bool>, ITransactionalRequest;
