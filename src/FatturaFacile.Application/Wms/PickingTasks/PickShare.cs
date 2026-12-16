// <copyright file="PickShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The units of a stop that serve one order.</summary>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="Requested">The units the order asked for at the stop.</param>
public sealed record PickShare(Guid SalesOrderId, decimal Requested);
