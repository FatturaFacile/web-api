// <copyright file="GetRfqPortalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="GetRfqPortalQuery"/>.
/// </summary>
/// <param name="access">The portal access rule.</param>
/// <param name="viewer">The portal viewer.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="context">The caller and the clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetRfqPortalQueryHandler(
    RfqPortalAccess access,
    RfqPortalViewer viewer,
    IRepository<Domain.Buying.Rfqs.RfqInvitation> invitations,
    RfqCallContext context,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetRfqPortalQuery, RfqPortalDto>
{
    /// <inheritdoc/>
    public Task<RfqPortalDto> Handle(GetRfqPortalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqPortalDto> HandleCoreAsync(GetRfqPortalQuery request, CancellationToken cancellationToken)
    {
        var session = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        if (session.Invitation.FirstViewedAt is null)
        {
            session.Invitation.MarkViewed(context.UtcNow);
            invitations.Update(session.Invitation);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await viewer.PresentAsync(session, request.Locale, cancellationToken).ConfigureAwait(false);
    }
}
