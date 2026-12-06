// <copyright file="RfqAwardPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Works out which bid line wins each awarded RFQ line (Laravel "AwardRfqHandler").
/// </summary>
public static class RfqAwardPlanner
{
    /// <summary>
    /// Plans the award.
    /// </summary>
    /// <param name="command">The award request.</param>
    /// <param name="snapshot">The lines and evaluatable bids of the RFQ.</param>
    /// <param name="today">The current day (a bid valid until an earlier day cannot win).</param>
    /// <returns>The winning items, in award order.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The award names an unknown, unsubmitted or expired bid, or a bad allocation (422).</exception>
    public static IReadOnlyList<AwardedItem> Plan(AwardRfqCommand command, RfqAwardSnapshot snapshot, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(snapshot);
        return command.IsSplit ? PlanSplit(command, snapshot, today) : PlanFull(command, snapshot, today);
    }

    private static void EnsureNotExpired(RfqBid bid, DateOnly today)
    {
        if (bid.ValidUntil is { } validUntil && validUntil < today)
        {
            throw ProcurementErrors.RuleViolation("bid_id", "The selected supplier bid has expired and cannot be awarded.");
        }
    }

    private static string Key(int index, string field) => "line_awards." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static List<AwardedItem> PlanFull(AwardRfqCommand command, RfqAwardSnapshot snapshot, DateOnly today)
    {
        var winner = (command.BidId is { } bidId
            ? snapshot.Bids.FirstOrDefault(b => b.Id == bidId)
            : snapshot.Bids.LastOrDefault(b => b.SupplierId == command.SupplierId))
            ?? throw ProcurementErrors.RuleViolation("bid_id", "The selected supplier bid does not belong to this RFQ or was not submitted.");

        EnsureNotExpired(winner, today);
        var lines = snapshot.Lines.ToDictionary(l => l.Id);
        var items = snapshot.BidLines.GetValueOrDefault(winner.Id, [])
            .Where(l => !l.IsNoBid && lines.ContainsKey(l.RfqLineId))
            .Select(l => new AwardedItem(lines[l.RfqLineId], winner, l))
            .ToList();
        return items.Count == 0
            ? throw ProcurementErrors.RuleViolation("bid_id", "The winning bid contains no quoted line items.")
            : items;
    }

    private static List<AwardedItem> PlanSplit(AwardRfqCommand command, RfqAwardSnapshot snapshot, DateOnly today)
    {
        if (command.LineAwards.Count == 0)
        {
            throw ProcurementErrors.RuleViolation("line_awards", "Split award requires at least one line allocation.");
        }

        var lines = snapshot.Lines.ToDictionary(l => l.Id);
        var bidLines = new Dictionary<Guid, (RfqBid Bid, RfqBidLine Line)>();
        foreach (var bid in snapshot.Bids)
        {
            foreach (var line in snapshot.BidLines.GetValueOrDefault(bid.Id, []))
            {
                bidLines[line.Id] = (bid, line);
            }
        }

        var seen = new HashSet<Guid>();
        var items = new List<AwardedItem>();
        for (var index = 0; index < command.LineAwards.Count; index++)
        {
            items.Add(Allocate(command.LineAwards[index], index, lines, bidLines, seen, today));
        }

        return items;
    }

    private static AwardedItem Allocate(
        RfqLineAward allocation,
        int index,
        Dictionary<Guid, RfqLine> lines,
        Dictionary<Guid, (RfqBid Bid, RfqBidLine Line)> bidLines,
        HashSet<Guid> seen,
        DateOnly today)
    {
        if (!seen.Add(allocation.RfqLineId))
        {
            throw ProcurementErrors.RuleViolation(Key(index, "rfq_line_id"), $"Duplicate RFQ line {allocation.RfqLineId} in the split award.");
        }

        if (!lines.TryGetValue(allocation.RfqLineId, out var rfqLine))
        {
            throw ProcurementErrors.RuleViolation(Key(index, "rfq_line_id"), $"RFQ line {allocation.RfqLineId} does not belong to this RFQ.");
        }

        if (!bidLines.TryGetValue(allocation.SupplierBidLineId, out var resolved))
        {
            throw ProcurementErrors.RuleViolation(Key(index, "supplier_bid_line_id"), $"Bid line {allocation.SupplierBidLineId} does not belong to a submitted bid of this RFQ.");
        }

        if (resolved.Line.RfqLineId != allocation.RfqLineId)
        {
            throw ProcurementErrors.RuleViolation(Key(index, "supplier_bid_line_id"), "Bid line does not match the specified RFQ line.");
        }

        if (resolved.Line.IsNoBid)
        {
            throw ProcurementErrors.RuleViolation(Key(index, "supplier_bid_line_id"), "Cannot award a line marked as No Bid.");
        }

        EnsureNotExpired(resolved.Bid, today);
        return new AwardedItem(rfqLine, resolved.Bid, resolved.Line);
    }
}
