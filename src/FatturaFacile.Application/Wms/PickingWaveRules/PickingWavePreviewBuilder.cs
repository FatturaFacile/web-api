// <copyright file="PickingWavePreviewBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Wms.Dashboard;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Simulates a picking wave (Laravel "WaveConsolidationService::preview"): takes the open sales orders that fit the criteria in
/// delivery-date order, checks the stock of the warehouse for each and applies the size caps. It is read only: no stock is held and
/// nothing is saved. The routed walk of the pick tasks arrives with the wave slices, so the distances and the task count are zero.
/// </summary>
/// <param name="selector">The order selector.</param>
/// <param name="stockLoader">The stock loader.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="carts">The picking carts.</param>
public sealed class PickingWavePreviewBuilder(PickingWaveOrderSelector selector, PickingWaveStockLoader stockLoader, IRepository<Contact> contacts, IRepository<PickingCart> carts)
{
    private const string MaxLinesReason = "max_lines";
    private const string MaxWeightReason = "max_weight";
    private const string NoStockReason = "no_stock";

    /// <summary>Simulates a wave.</summary>
    /// <param name="criteria">The criteria.</param>
    /// <param name="strategy">The picking strategy.</param>
    /// <param name="cartId">The cart a cluster wave would use.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The simulation.</returns>
    public Task<PickingWavePreviewDto> BuildAsync(PickingWaveCriteria criteria, string strategy, Guid? cartId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(strategy);
        return BuildCoreAsync(criteria, strategy, cartId, cancellationToken);
    }

    private static string Weight(decimal value) =>
        Math.Round(value, 3, MidpointRounding.AwayFromZero).ToString("F3", CultureInfo.InvariantCulture);

    private static string CustomerName(Contact? contact) => contact is null ? string.Empty : Describe(contact);

    private static string Describe(Contact contact) =>
        string.IsNullOrEmpty(contact.CompanyName) ? $"{contact.FirstName} {contact.LastName}".Trim() : contact.CompanyName;

    private static string? CapReason(PickingWaveCriteria criteria, WaveTally tally, int openLines, decimal orderWeight)
    {
        if (criteria.MaxLines is { } maxLines && tally.LineCount + openLines > maxLines)
        {
            return MaxLinesReason;
        }

        var heavier = criteria.MaxWeightKg is { } maxWeight && Math.Round(tally.TotalWeight + orderWeight, 3, MidpointRounding.AwayFromZero) > maxWeight;
        return heavier ? MaxWeightReason : null;
    }

    private static void Fill(PickingWaveCriteria criteria, IReadOnlyList<PickingWaveCandidate> candidates, PickingWaveStock stock, IReadOnlyDictionary<Guid, Contact> contactRows, WaveTally tally)
    {
        foreach (var candidate in candidates)
        {
            if (criteria.MaxOrders is { } maxOrders && tally.Taken.Count >= maxOrders)
            {
                break;
            }

            var order = candidate.Order;
            var openLines = candidate.Open.Count;
            var orderWeight = candidate.Open.Sum(i => PickingWaveStock.OpenQuantity(i) * stock.UnitWeight(i.ProductId!.Value));
            var reason = CapReason(criteria, tally, openLines, orderWeight);
            if (reason is not null)
            {
                tally.Skipped.Add(new PickingWaveSkippedDto(order.Id, order.OrderNumber, reason));
                continue;
            }

            var supply = stock.Supply(candidate.Open);
            if (supply.Units <= 0m)
            {
                tally.Skipped.Add(new PickingWaveSkippedDto(order.Id, order.OrderNumber, NoStockReason));
                continue;
            }

            var customer = CustomerName(contactRows.GetValueOrDefault(order.ContactId));
            tally.Taken.Add(new PickingWavePreviewOrderDto(order.Id, order.OrderNumber, customer, openLines, DashboardFormat.Quantity(supply.Units), Weight(orderWeight), supply.Shortages));
            tally.Add(openLines, supply, orderWeight);
        }
    }

    private async Task<PickingWavePreviewDto> BuildCoreAsync(PickingWaveCriteria criteria, string strategy, Guid? cartId, CancellationToken cancellationToken)
    {
        var candidates = await selector.SelectAsync(criteria, cancellationToken).ConfigureAwait(false);
        var productIds = candidates.SelectMany(c => c.Open).Select(i => i.ProductId!.Value).Distinct().ToList();
        var stock = await stockLoader.LoadAsync(criteria.WarehouseId, productIds, cancellationToken).ConfigureAwait(false);
        var contactIds = candidates.Select(c => c.Order.ContactId).Distinct().ToList();
        var contactRows = contactIds.Count == 0
            ? []
            : (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var tally = new WaveTally();
        Fill(criteria, candidates, stock, contactRows, tally);
        var cart = cartId is { } id ? await carts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var cluster = string.Equals(strategy, WmsPickingStrategies.Cluster, StringComparison.Ordinal);
        var totals = new PickingWavePreviewTotalsDto(
            tally.Taken.Count,
            tally.SuppliedLines,
            DashboardFormat.Quantity(tally.Units),
            Weight(tally.TotalWeight),
            cluster ? tally.Taken.Count : 0,
            cart?.SlotCount,
            EstimatedWalkDistanceMeters: 0m,
            BaselineWalkDistanceMeters: 0m,
            DistanceSavedPercent: 0m,
            Tasks: 0);
        return new PickingWavePreviewDto(strategy, tally.Taken, totals, tally.Skipped);
    }

    private sealed class WaveTally
    {
        public List<PickingWavePreviewOrderDto> Taken { get; } = [];

        public List<PickingWaveSkippedDto> Skipped { get; } = [];

        public decimal TotalWeight { get; private set; }

        public decimal Units { get; private set; }

        public int LineCount { get; private set; }

        public int SuppliedLines { get; private set; }

        public void Add(int openLines, PickingWaveSupply supply, decimal orderWeight)
        {
            LineCount += openLines;
            SuppliedLines += supply.Lines;
            Units += supply.Units;
            TotalWeight += orderWeight;
        }
    }
}
