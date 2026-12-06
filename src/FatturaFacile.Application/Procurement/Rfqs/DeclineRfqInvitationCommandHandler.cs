// <copyright file="DeclineRfqInvitationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="DeclineRfqInvitationCommand"/> (Laravel "DeclineRfqInvitationHandler").
/// </summary>
/// <param name="access">The portal access rule.</param>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="suppliers">The supplier repository.</param>
public sealed class DeclineRfqInvitationCommandHandler(
    RfqPortalAccess access,
    RfqWorkspace workspace,
    IRepository<RfqInvitation> invitations,
    IRepository<Supplier> suppliers)
    : IRequestHandler<DeclineRfqInvitationCommand, RfqInvitationDto>
{
    /// <inheritdoc/>
    public Task<RfqInvitationDto> Handle(DeclineRfqInvitationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqInvitationDto> HandleCoreAsync(DeclineRfqInvitationCommand request, CancellationToken cancellationToken)
    {
        var session = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        if (!RfqStatuses.IsOpenForBidding(session.Rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", "This RFQ can no longer be declined.");
        }

        var invitation = session.Invitation;
        if (!InvitationStatuses.CanDecline(invitation.Status))
        {
            throw ProcurementErrors.RuleViolation("invitation", "This invitation can no longer be declined.");
        }

        var reason = ProcurementInputs.Text(request.Reason);
        invitation.Decline(reason, workspace.UtcNow);
        invitations.Update(invitation);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supplier_id"] = invitation.SupplierId, ["declined_reason"] = reason };
        await workspace.RecordAsync(session.Rfq, "invitation_declined", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        var supplier = await suppliers.GetByIdAsync(invitation.SupplierId, cancellationToken).ConfigureAwait(false);
        return RfqAssembler.MapInvitation(invitation, supplier);
    }
}
