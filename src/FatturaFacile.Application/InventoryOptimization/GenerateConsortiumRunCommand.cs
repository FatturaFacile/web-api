// <copyright file="GenerateConsortiumRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The generate consortium run command.</summary>
/// <param name="ConsortiumId">The consortium id.</param>
public sealed record GenerateConsortiumRunCommand(Guid ConsortiumId) : ICommand<ConsortiumRunDto>, ITransactionalRequest;
