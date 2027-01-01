// <copyright file="CreatePurchaseDraftsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The create purchase drafts command.</summary>
/// <param name="CalculationIds">The calculation ids.</param>
public sealed record CreatePurchaseDraftsCommand(IReadOnlyList<Guid>? CalculationIds) : ICommand<PurchaseDraftResultDto>, ITransactionalRequest;
