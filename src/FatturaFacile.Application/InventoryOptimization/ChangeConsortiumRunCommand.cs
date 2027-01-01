// <copyright file="ChangeConsortiumRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The change consortium run command.</summary>
/// <param name="Id">The id.</param>
/// <param name="Action">The action.</param>
public sealed record ChangeConsortiumRunCommand(Guid Id, ConsortiumRunAction Action) : ICommand<ConsortiumRunDto>, ITransactionalRequest;
