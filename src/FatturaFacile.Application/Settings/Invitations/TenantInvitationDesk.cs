// <copyright file="TenantInvitationDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Settings.Members;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Issues the links of invitations and builds their list rows.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="clock">The clock.</param>
public sealed class TenantInvitationDesk(MemberAdministration administration, IAccountGateway accounts, IAuthMailer mailer, IDateTimeProvider clock)
{
    /// <summary>The days an invitation link stays valid.</summary>
    public const int ValidDays = 7;

    /// <summary>The status reported for a pending invitation past its expiry.</summary>
    public const string Expired = "expired";

    /// <summary>
    /// Builds the list row of an invitation.
    /// </summary>
    /// <param name="invitation">The invitation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    public Task<TenantInvitationDto> DescribeAsync(TenantInvitation invitation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invitation);
        return DescribeCoreAsync(invitation, cancellationToken);
    }

    /// <summary>
    /// Mails the link of an invitation.
    /// </summary>
    /// <param name="invitation">The invitation.</param>
    /// <param name="token">The clear token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the mail was handed over.</returns>
    public Task SendAsync(TenantInvitation invitation, string token, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invitation);
        return mailer.SendAsync(new AuthMail(AuthMailKind.Invitation, invitation.Email, invitation.Email, "it", token, invitation.ExpiresAt ?? clock.UtcNow.AddDays(ValidDays)), cancellationToken);
    }

    private async Task<TenantInvitationDto> DescribeCoreAsync(TenantInvitation invitation, CancellationToken cancellationToken)
    {
        var inviter = invitation.InvitedBy is { } by ? await accounts.FindByIdAsync(by, cancellationToken).ConfigureAwait(false) : null;
        var modules = await administration.ModulesAsync(cancellationToken).ConfigureAwait(false);
        var lapsed = string.Equals(invitation.Status, TenantInvitation.Pending, StringComparison.Ordinal) && !invitation.CanBeAccepted(clock.UtcNow);
        return new TenantInvitationDto
        {
            Id = invitation.Id,
            Email = invitation.Email,
            Role = invitation.Role,
            Modules = MemberAccessLevels.LevelsOf(invitation.Modules, modules),
            Status = lapsed ? Expired : invitation.Status,
            InvitedBy = inviter?.Name,
            ExpiresAt = invitation.ExpiresAt,
            AcceptedAt = invitation.AcceptedAt,
            LastSentAt = invitation.LastSentAt,
            CreatedAt = invitation.CreatedAt,
        };
    }
}
