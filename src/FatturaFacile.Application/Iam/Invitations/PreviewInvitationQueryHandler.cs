// <copyright file="PreviewInvitationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// Handles <see cref="PreviewInvitationQuery"/>.
/// </summary>
/// <param name="lookup">The invitation lookup.</param>
public sealed class PreviewInvitationQueryHandler(InvitationLookup lookup) : IRequestHandler<PreviewInvitationQuery, InvitationPreviewDto>
{
    /// <inheritdoc/>
    public Task<InvitationPreviewDto> Handle(PreviewInvitationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Token!, cancellationToken);
    }

    private async Task<InvitationPreviewDto> HandleCoreAsync(string token, CancellationToken cancellationToken)
    {
        var found = await lookup.RequirePendingAsync(token, cancellationToken).ConfigureAwait(false);
        return new InvitationPreviewDto
        {
            Email = found.Invitation.Email,
            Role = found.Invitation.Role,
            TenantId = found.Tenant.Id,
            TenantName = found.Tenant.Name,
            Modules = found.Invitation.Modules,
            ExpiresAt = found.Invitation.ExpiresAt,
            HasAccount = found.Account is not null,
        };
    }
}
