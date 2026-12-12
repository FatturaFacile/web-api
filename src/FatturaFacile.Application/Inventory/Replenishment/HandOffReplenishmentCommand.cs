// <copyright file="HandOffReplenishmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Hands the reorder rules that are below their reorder point over to the procurement module as purchase suggestions
/// ("POST /api/v1/inventory/replenishment/hand-off").
/// </summary>
public sealed record HandOffReplenishmentCommand : ICommand<ReplenishmentHandOffDto>, ITransactionalRequest;
