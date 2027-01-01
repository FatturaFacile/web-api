// <copyright file="SyncPriceBreaksCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The sync price breaks command.</summary>
/// <param name="ConsortiumId">The consortium id.</param>
/// <param name="Breaks">The breaks.</param>
public sealed record SyncPriceBreaksCommand(Guid ConsortiumId, IReadOnlyList<PriceBreakInput>? Breaks) : ICommand<ConsortiumDto>, ITransactionalRequest;
