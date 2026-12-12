// <copyright file="PreviewPickingWaveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Handles <see cref="PreviewPickingWaveQuery"/> (Laravel "PickingWaveRuleController::preview"): the criteria are those of the rule,
/// overridden by every filter that was sent with a value.
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="builder">The wave simulator.</param>
public sealed class PreviewPickingWaveQueryHandler(IRepository<PickingWaveRule> rules, PickingWavePreviewBuilder builder)
    : IRequestHandler<PreviewPickingWaveQuery, PickingWavePreviewDto>
{
    /// <inheritdoc/>
    public Task<PickingWavePreviewDto> Handle(PreviewPickingWaveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<Guid> Ids(IReadOnlyList<string>? values) =>
        values is null ? [] : [.. values.Select(Guid.Parse)];

    private static PickingWaveCriteria Criteria(PickingWaveRule rule, PreviewPickingWaveQuery query) => new()
    {
        WarehouseId = query.WarehouseId.Value ?? rule.WarehouseId,
        CustomerId = query.CustomerId.Value,
        CarrierIds = query.CarrierIds.Value is { Count: > 0 } sent ? Ids(sent) : rule.CarrierIds,
        DeliveryDateFrom = query.DeliveryDateFrom.Value is { } from ? DateOnly.FromDateTime(from) : null,
        DeliveryDateTo = query.DeliveryDateTo.Value is { } to ? DateOnly.FromDateTime(to) : null,
        CutoffTime = WmsRules.ParseTime(query.CutoffTime.Value) ?? rule.CutoffTime,
        ProductCategoryId = query.ProductCategoryId.Value,
        SingleLineOnly = query.SingleLineOnly.Value ?? rule.SingleLineOnly,
        ShippingZone = string.IsNullOrEmpty(query.ShippingZone.Value) ? rule.ShippingZone : query.ShippingZone.Value,
        CountryCodes = query.CountryCodes.Value is { Count: > 0 } countries ? countries : rule.CountryCodes,
        PostalCodePrefixes = query.PostalCodePrefixes.Value is { Count: > 0 } prefixes ? prefixes : rule.PostalCodePrefixes,
        DeliveryPriority = query.DeliveryPriority.Value ?? rule.DeliveryPriority,
        MaxOrders = query.MaxOrders.Value ?? rule.MaxOrdersPerWave,
        MaxLines = query.MaxLines.Value ?? rule.MaxLinesPerWave,
        MaxWeightKg = query.MaxWeightKg.Value ?? rule.MaxTotalWeightKg,
        SalesOrderIds = Ids(query.SalesOrderIds.Value),
    };

    private async Task<PickingWavePreviewDto> HandleCoreAsync(PreviewPickingWaveQuery query, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(query.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingWaveRuleNotFound();
        if (!rule.IsActive)
        {
            throw WmsErrors.PickingWaveRuleInactive();
        }

        var strategy = query.Strategy.Value ?? rule.DefaultPickingStrategy;
        return await builder.BuildAsync(Criteria(rule, query), strategy, query.CartId.Value, cancellationToken).ConfigureAwait(false);
    }
}
