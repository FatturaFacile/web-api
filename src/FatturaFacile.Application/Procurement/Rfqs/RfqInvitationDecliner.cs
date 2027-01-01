// <copyright file="RfqInvitationDecliner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>Records that an invited supplier will not bid.</summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="invitations">The invitations.</param>
public sealed class RfqInvitationDecliner(RfqWorkspace workspace, IRepository<RfqInvitation> invitations)
{
    /// <summary>Declines the invitation.</summary>
    /// <param name="session">The invited supplier.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DeclineAsync(RfqPortalSession session, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return DeclineCoreAsync(session, reason, cancellationToken);
    }

    private async Task DeclineCoreAsync(RfqPortalSession session, string? reason, CancellationToken cancellationToken)
    {
        if (!RfqStatuses.IsOpenForBidding(session.Rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", "This RFQ can no longer be declined.");
        }

        var invitation = session.Invitation;
        if (!InvitationStatuses.CanDecline(invitation.Status))
        {
            throw ProcurementErrors.RuleViolation("invitation", "This invitation can no longer be declined.");
        }

        var text = ProcurementInputs.Text(reason);
        invitation.Decline(text, workspace.UtcNow);
        invitations.Update(invitation);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supplier_id"] = invitation.SupplierId, ["declined_reason"] = text };
        await workspace.RecordAsync(session.Rfq, "invitation_declined", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
    }
}
