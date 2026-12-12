// <copyright file="ShipPickListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Confirms the shipment of a completed pick list of a sales order ("POST /api/v1/inventory/pick-lists/{id}/ship"): the delivery note is
/// issued for exactly the quantities that were picked and the goods leave from the staging bins.
/// </summary>
/// <param name="Id">The pick list.</param>
public sealed record ShipPickListCommand(Guid Id) : ICommand<ShipPickListResultDto>, ITransactionalRequest;
