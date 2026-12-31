// <copyright file="SdsLedgerFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The filters of the delivery ledger.</summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Status">The delivery status.</param>
/// <param name="Trigger">The trigger.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record SdsLedgerFilter(Guid? CustomerId, Guid? ProductId, string? Status, string? Trigger, DateOnly? From, DateOnly? To);
