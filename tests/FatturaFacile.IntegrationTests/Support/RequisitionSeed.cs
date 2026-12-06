// <copyright file="RequisitionSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The content of a seeded requisition: identical lines under one header.
/// </summary>
public sealed record RequisitionSeed
{
    public string Currency { get; init; } = "EUR";

    public decimal Quantity { get; init; } = 10m;

    public decimal Price { get; init; } = 5m;

    public int LineCount { get; init; } = 1;

    public Guid? Requester { get; init; }

    public Guid? CostCenter { get; init; }

    public Guid? Project { get; init; }

    public string Urgency { get; init; } = "normal";

    public string Description { get; init; } = "Chairs";

    public Action<PurchaseRequisition>? Configure { get; init; }
}
