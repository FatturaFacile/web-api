// <copyright file="LotRecallKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The key figures of a recall dossier.
/// </summary>
/// <param name="TotalReceived">The quantity received (the stock plus what was shipped or consumed, as no receipt trail exists yet).</param>
/// <param name="TotalProduced">The quantity produced from components.</param>
/// <param name="TotalConsumedInProduction">The quantity consumed as a component of other lots.</param>
/// <param name="TotalShipped">The quantity shipped to customers.</param>
/// <param name="RemainingOnHand">The quantity still on hand.</param>
/// <param name="RemainingAvailable">The quantity still available.</param>
/// <param name="QuarantinedOrBlockedQty">The quantity on hand of the lots that are restricted.</param>
/// <param name="AffectedLotsCount">The affected lots.</param>
/// <param name="AffectedSerialsCount">The affected serial numbers.</param>
/// <param name="AffectedCustomersCount">The affected customers.</param>
/// <param name="AffectedDdtsCount">The affected delivery notes.</param>
/// <param name="AffectedInvoicesCount">The affected invoices.</param>
public sealed record LotRecallKpisDto(
    decimal TotalReceived,
    decimal TotalProduced,
    decimal TotalConsumedInProduction,
    decimal TotalShipped,
    decimal RemainingOnHand,
    decimal RemainingAvailable,
    decimal QuarantinedOrBlockedQty,
    int AffectedLotsCount,
    int AffectedSerialsCount,
    int AffectedCustomersCount,
    int AffectedDdtsCount,
    int AffectedInvoicesCount);
