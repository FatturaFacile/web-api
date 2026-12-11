// <copyright file="SaveToleranceSettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Saves the tolerance of a scope, replacing the one already set ("PUT /api/v1/goods-receipts/tolerance-settings").
/// </summary>
public sealed record SaveToleranceSettingCommand : ICommand<ToleranceSettingDto>, ITransactionalRequest
{
    /// <summary>Gets the scope (required: tenant, supplier, item or purchase_order_line).</summary>
    public Optional<string?> ScopeType { get; init; }

    /// <summary>Gets the record of the scope (required unless the scope is the tenant).</summary>
    public Optional<Guid?> ScopeId { get; init; }

    /// <summary>Gets the over-delivery tolerance in percent (required, 0 to 100).</summary>
    public Optional<decimal?> OverDeliveryTolerancePct { get; init; }

    /// <summary>Gets the under-delivery tolerance in percent (required, 0 to 100).</summary>
    public Optional<decimal?> UnderDeliveryTolerancePct { get; init; }

    /// <summary>Gets the enforcement mode (required: warn or block_require_buyer_approval).</summary>
    public Optional<string?> EnforcementMode { get; init; }
}
