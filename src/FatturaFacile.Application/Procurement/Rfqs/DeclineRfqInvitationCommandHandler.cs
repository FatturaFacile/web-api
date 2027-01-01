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
/// <param name="decliner">Records the refusal.</param>
/// <param name="suppliers">The suppliers.</param>
public sealed class DeclineRfqInvitationCommandHandler(
    RfqPortalAccess access,
    RfqInvitationDecliner decliner,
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
        var invitation = session.Invitation;
        await decliner.DeclineAsync(session, request.Reason, cancellationToken).ConfigureAwait(false);
        var supplier = await suppliers.GetByIdAsync(invitation.SupplierId, cancellationToken).ConfigureAwait(false);
        return RfqAssembler.MapInvitation(invitation, supplier);
    }
}
