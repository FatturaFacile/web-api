// <copyright file="RfqBidRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The rules a bid has to satisfy before it is stored (Laravel "SubmitExternalSupplierBidHandler").
/// </summary>
public static class RfqBidRules
{
    private const string InvitationField = "invitation";

    /// <summary>
    /// Checks that the RFQ and the invitation still take bids and that the bid lines are consistent.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="supplierInvitation">The invitation of the supplier.</param>
    /// <param name="command">The bid.</param>
    /// <param name="rfqLines">The lines of the RFQ.</param>
    /// <param name="existing">The bid the supplier already has, if any.</param>
    /// <param name="now">The current instant.</param>
    /// <exception cref="Exceptions.RequestValidationException">The bid is not acceptable (422).</exception>
    public static void Check(Rfq rfq, RfqInvitation supplierInvitation, SubmitRfqBidCommand command, IReadOnlyList<RfqLine> rfqLines, RfqBid? existing, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(supplierInvitation);
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(rfqLines);
        CheckWindow(rfq, supplierInvitation, now);
        if (!command.IsFinal && existing is not null && InvitationStatuses.IsEvaluatableBid(existing.Status))
        {
            throw ProcurementErrors.RuleViolation("action", "A submitted bid cannot be reverted to draft; submit a revision instead.");
        }

        CheckLines(command, rfqLines);
    }

    private static void CheckWindow(Rfq rfq, RfqInvitation supplierInvitation, DateTime now)
    {
        if (!RfqStatuses.IsOpenForBidding(rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", "This RFQ is no longer open for bidding.");
        }

        if (now > rfq.EffectiveDeadline())
        {
            throw ProcurementErrors.RuleViolation("submission_deadline", "The submission deadline for this RFQ has passed.");
        }

        if (!InvitationStatuses.CanSubmitBid(supplierInvitation.Status))
        {
            throw ProcurementErrors.RuleViolation(InvitationField, "This supplier invitation is no longer eligible to submit bids.");
        }
    }

    private static void CheckLines(SubmitRfqBidCommand command, IReadOnlyList<RfqLine> rfqLines)
    {
        var known = rfqLines.Select(l => l.Id).ToHashSet();
        var seen = new HashSet<Guid>();
        var quoted = 0;
        for (var index = 0; index < command.Lines.Count; index++)
        {
            var line = command.Lines[index];
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".rfq_line_id";
            if (!known.Contains(line.RfqLineId))
            {
                throw ProcurementErrors.RuleViolation(key, $"Bid line {index.ToString(CultureInfo.InvariantCulture)} references a line not belonging to this RFQ.");
            }

            if (!seen.Add(line.RfqLineId))
            {
                throw ProcurementErrors.RuleViolation(key, $"Duplicate RFQ line {line.RfqLineId} in bid payload.");
            }

            if (line.IsNoBid)
            {
                continue;
            }

            quoted++;
            if (command.IsFinal && line.UnitPrice is null or < 0m)
            {
                throw ProcurementErrors.RuleViolation("lines." + index.ToString(CultureInfo.InvariantCulture) + ".unit_price", "A valid non-negative unit price is required for quoted lines.");
            }
        }

        if (command.IsFinal && quoted == 0)
        {
            throw ProcurementErrors.RuleViolation("lines", "At least one line must be quoted to submit a bid. Use decline if you cannot bid.");
        }
    }
}
