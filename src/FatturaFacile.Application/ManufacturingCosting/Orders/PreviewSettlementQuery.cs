// <copyright file="PreviewSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Previews the settlement of an order without writing.</summary>
public sealed record PreviewSettlementQuery : SettlementFields, IQuery<SettlementPlan>;
