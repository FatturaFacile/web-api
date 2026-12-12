// <copyright file="InboundTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A transfer order on its way to a warehouse.
/// </summary>
/// <param name="Id">The transfer order.</param>
/// <param name="TransferNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="SourceWarehouse">The name of the warehouse it leaves.</param>
/// <param name="DestinationWarehouse">The name of the warehouse it goes to.</param>
/// <param name="ShippedAt">When it was shipped.</param>
public sealed record InboundTransferDto(Guid Id, string TransferNumber, string Status, string? SourceWarehouse, string? DestinationWarehouse, DateTime? ShippedAt);
