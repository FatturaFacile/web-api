// <copyright file="RfqBidFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Seeds supplier bids on the RFQs of a <see cref="ProcurementHarness"/> without going through the portal.
/// </summary>
public static class RfqBidFixtures
{
    public static Rfq TheRfq(this ProcurementHarness harness) => harness.Repository<Rfq>().Items.Single();

    /// <summary>
    /// Creates and publishes an RFQ (one line, "Laptop" times five) inviting the given suppliers.
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="suppliers">The invited suppliers.</param>
    /// <returns>The published RFQ.</returns>
    public static Task<Rfq> PublishRfqAsync(this ProcurementHarness harness, params Supplier[] suppliers)
    {
        ArgumentNullException.ThrowIfNull(harness);
        return PublishCoreAsync(harness, suppliers);
    }

    /// <summary>
    /// Adds a second line to the only RFQ of the harness.
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="description">The description of the line.</param>
    /// <returns>The new line.</returns>
    public static RfqLine AddRfqLine(this ProcurementHarness harness, Rfq rfq, string description = "Mouse")
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(rfq);
        var repository = harness.Repository<RfqLine>();
        var line = new RfqLine(rfq.Id, repository.Items.Count(l => l.RfqId == rfq.Id) + 1, description, 3m);
        line.AssignTenant(harness.Tenant);
        repository.Items.Add(line);
        return line;
    }

    public static RfqInvitation InvitationOf(this ProcurementHarness harness, Supplier supplier) =>
        harness.Repository<RfqInvitation>().Items.Single(i => i.SupplierId == supplier.Id);

    /// <summary>
    /// Stores a bid of a supplier with one line per quote.
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="supplier">The bidding supplier.</param>
    /// <param name="status">The status of the bid.</param>
    /// <param name="quotes">The lines.</param>
    /// <returns>The bid.</returns>
    public static RfqBid AddBid(this ProcurementHarness harness, Rfq rfq, Supplier supplier, string status, params RfqQuote[] quotes)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(supplier);
        var invitation = harness.InvitationOf(supplier);
        var bid = new RfqBid(rfq.Id, supplier.Id, invitation.Id);
        bid.AssignTenant(harness.Tenant);
        var lead = quotes.Where(q => q.LeadTimeDays is not null).Max(q => q.LeadTimeDays);
        bid.Revise(new RfqBidHeader(
            "Q-" + supplier.SupplierCode,
            DateOnly.FromDateTime(harness.Now),
            harness.Today.AddDays(30),
            "EUR",
            1m,
            30,
            null,
            0m,
            0m,
            0m,
            0m,
            lead,
            status,
            null,
            null,
            null,
            harness.Now));
        harness.Repository<RfqBid>().Items.Add(bid);
        var total = 0m;
        foreach (var quote in quotes)
        {
            var noBid = quote.UnitPrice is null;
            var price = quote.UnitPrice ?? 0m;
            var line = new RfqBidLine(bid.Id, quote.Line.Id, noBid, quote.Line.Quantity, price, 0m);
            line.AssignTenant(harness.Tenant);
            var lineTotal = price * quote.Line.Quantity;
            line.SetPricing(price, lineTotal, 22m, quote.LeadTimeDays, null, null);
            total += lineTotal;
            harness.Repository<RfqBidLine>().Items.Add(line);
        }

        bid.SetTotals(total, total, 0m, total);
        return bid;
    }

    private static async Task<Rfq> PublishCoreAsync(ProcurementHarness harness, Supplier[] suppliers)
    {
        var draft = await harness.CreateDraftAsync([.. suppliers.Select(s => s.Id)]);
        _ = await harness.Send(new PublishRfqCommand(draft.Id));
        return harness.TheRfq();
    }
}
