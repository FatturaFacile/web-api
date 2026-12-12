// <copyright file="RmaEligibility.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Policies;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// The eligibility rules of a return (Laravel "ReturnEligibilityService"): the return window counted from the date of the sale, the
/// warranty, the lot and serial history of the goods and the quantity that can still be returned of every line (what other returns
/// already took back is deducted, the returns of the returns module included, so a line is never returned beyond what was sold).
/// </summary>
/// <param name="policies">The policy resolver.</param>
/// <param name="returned">The quantities other returns took back.</param>
/// <param name="traceability">The check of lots and serial numbers.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class RmaEligibility(
    RmaPolicyResolver policies,
    RmaReturnedQuantities returned,
    RmaTraceabilityChecker traceability,
    ITenantCalendar calendar)
{
    /// <summary>
    /// Describes a source: the window and warranty state and every line with the quantity still returnable.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="legalEntityId">The legal entity whose policy applies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<RmaSourceDto> DescribeAsync(RmaSource source, Guid? legalEntityId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return DescribeCoreAsync(source, legalEntityId, cancellationToken);
    }

    /// <summary>
    /// Validates the requested lines against the source.
    /// </summary>
    /// <param name="source">The source of the return.</param>
    /// <param name="lines">The requested lines.</param>
    /// <param name="legalEntityId">The legal entity whose policy applies.</param>
    /// <param name="customerId">The customer who returns.</param>
    /// <param name="overrideWindow">Whether the caller asks to accept the return after its window.</param>
    /// <param name="mayOverride">Whether the caller may grant the override.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines ready to be stored and whether the window was overridden.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">A rule is broken.</exception>
    public Task<CheckedRma> ValidateAsync(RmaSource source, IReadOnlyList<RmaRequestedLine> lines, Guid? legalEntityId, Guid customerId, bool overrideWindow, bool mayOverride, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(lines);
        return ValidateCoreAsync(source, lines, legalEntityId, customerId, overrideWindow, mayOverride, cancellationToken);
    }

    private static bool WithinWindow(RmaSource source, RmaPolicy policy, DateOnly today) => source.Date.AddDays(policy.ReturnWindowDays) >= today;

    private static DateOnly WarrantyEnd(RmaSource source, RmaPolicy policy) => source.Date.AddMonths(policy.WarrantyMonths);

    private static void RequireOverride(RmaPolicy policy, bool overrideWindow, bool mayOverride)
    {
        if (!overrideWindow || !mayOverride)
        {
            throw overrideWindow ? RmaEngineErrors.OverrideRefused() : RmaEngineErrors.WindowPassed(policy.ReturnWindowDays);
        }
    }

    private static (Guid? Invoice, Guid? Order) Keys(RmaSource source, Guid lineId) =>
        string.Equals(source.Type, RmaEngineSourceTypes.Invoice, StringComparison.Ordinal) ? (lineId, null) : (null, lineId);

    private async Task<RmaSourceDto> DescribeCoreAsync(RmaSource source, Guid? legalEntityId, CancellationToken cancellationToken)
    {
        var policy = await policies.ForAsync(legalEntityId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var warrantyEnd = WarrantyEnd(source, policy);
        var lines = new List<RmaSourceLineDto>(source.Lines.Count);
        foreach (var line in source.Lines.Values)
        {
            var (invoice, order) = Keys(source, line.Id);
            var already = await returned.OfAsync(invoice, order, exceptRmaId: null, cancellationToken).ConfigureAwait(false);
            lines.Add(new RmaSourceLineDto(
                line.Id,
                line.ProductId,
                line.Description,
                RmaRounding.Fourth(line.Quantity),
                RmaRounding.Fourth(already),
                RmaRounding.Fourth(Math.Max(0m, line.Quantity - already)),
                line.UnitPrice,
                line.TaxRate));
        }

        return new RmaSourceDto(
            source.Type,
            source.Id,
            source.Number,
            source.Date,
            source.CustomerId,
            source.Country,
            source.Currency,
            policy.ReturnWindowDays,
            WithinWindow(source, policy, today),
            warrantyEnd,
            warrantyEnd >= today,
            Math.Max(0, today.DayNumber - source.Date.DayNumber),
            lines);
    }

    private async Task<CheckedRma> ValidateCoreAsync(RmaSource source, IReadOnlyList<RmaRequestedLine> lines, Guid? legalEntityId, Guid customerId, bool overrideWindow, bool mayOverride, CancellationToken cancellationToken)
    {
        if (source.CustomerId != customerId)
        {
            throw RmaEngineErrors.MismatchedCustomer();
        }

        var policy = await policies.ForAsync(legalEntityId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var windowOpen = WithinWindow(source, policy, today);
        var warrantyOpen = WarrantyEnd(source, policy) >= today;
        var overridden = false;
        var requested = new Dictionary<Guid, decimal>();
        var checkedLines = new List<CheckedRmaLine>(lines.Count);
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var sourceLine = source.Lines.GetValueOrDefault(line.SourceLineId) ?? throw RmaEngineErrors.ForeignLine(index);
            var quantity = RmaRounding.Fourth(line.RequestedQty);
            var serial = await traceability.SerialOfAsync(sourceLine.ProductId, line.SerialNumber, source, customerId, policy, cancellationToken).ConfigureAwait(false);
            var lot = await traceability.LotOfAsync(sourceLine.ProductId, line.LotNumber, policy, cancellationToken).ConfigureAwait(false);
            var warrantyOpenForLine = serial?.WarrantyEndDate is { } serialEnd ? serialEnd >= today : warrantyOpen;
            if (RmaEngineReasons.IsWarrantyBound(line.ReasonCode))
            {
                if (!warrantyOpenForLine)
                {
                    throw RmaEngineErrors.WarrantyOver(index, policy.WarrantyMonths);
                }
            }
            else if (!windowOpen)
            {
                RequireOverride(policy, overrideWindow, mayOverride);
                overridden = true;
            }

            requested[sourceLine.Id] = requested.GetValueOrDefault(sourceLine.Id) + quantity;
            var (invoice, order) = Keys(source, sourceLine.Id);
            var available = sourceLine.Quantity - await returned.OfAsync(invoice, order, exceptRmaId: null, cancellationToken).ConfigureAwait(false);
            if (requested[sourceLine.Id] > available)
            {
                throw RmaEngineErrors.TooMuchReturned(index, RmaRounding.Fourth(Math.Max(0m, available)), sourceLine.Description);
            }

            if (serial is not null && await traceability.InOpenReturnAsync(line.SerialNumber!, cancellationToken).ConfigureAwait(false))
            {
                throw RmaEngineErrors.SerialOpen(index, line.SerialNumber!);
            }

            checkedLines.Add(new CheckedRmaLine(source, sourceLine, line with { RequestedQty = quantity }, lot?.Id ?? serial?.LotId, lot?.SupplierId));
        }

        return new CheckedRma(overridden, checkedLines);
    }
}
