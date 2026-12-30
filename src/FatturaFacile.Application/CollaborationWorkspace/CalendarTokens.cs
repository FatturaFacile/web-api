// <copyright file="CalendarTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Keeps the calendar access of a member alive.</summary>
/// <param name="identities">The linked accounts.</param>
/// <param name="vault">The token vault.</param>
/// <param name="gateway">The calendars.</param>
/// <param name="clock">The clock.</param>
public sealed class CalendarTokens(
    IRepository<WorkspaceUserIdentity> identities,
    WorkspaceTokenVault vault,
    ICalendarGateway gateway,
    TimeProvider clock)
{
    private static readonly TimeSpan Skew = TimeSpan.FromMinutes(2);

    /// <summary>Gets the linked account a calendar belongs to.</summary>
    /// <param name="userId">The member.</param>
    /// <param name="provider">The calendar provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The account is not linked.</exception>
    public async Task<WorkspaceUserIdentity> RequireIdentityAsync(Guid userId, string provider, CancellationToken cancellationToken)
    {
        var platform = string.Equals(provider, CalendarProviders.MicrosoftOutlook, StringComparison.Ordinal) ? WorkspacePlatforms.Teams : WorkspacePlatforms.Google;
        var rows = await identities.ListAsync(i => i.UserId == userId && i.PlatformType == platform && i.VerifiedAt != null, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : throw CollaborationWorkspaceErrors.CalendarNotLinked();
    }

    /// <summary>Gets a valid access token, renewing it when needed.</summary>
    /// <param name="userId">The member.</param>
    /// <param name="provider">The calendar provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The token. A renewed one is tracked and saved by the caller.</returns>
    /// <exception cref="UpstreamFailureException">The access cannot be renewed.</exception>
    public async Task<string> AccessAsync(Guid userId, string provider, CancellationToken cancellationToken)
    {
        var identity = await RequireIdentityAsync(userId, provider, cancellationToken).ConfigureAwait(false);
        var tokens = vault.Open(identity.ProtectedTokens);
        if (tokens.TryGetValue("access_token", out var access)
            && tokens.TryGetValue("expires_at", out var until)
            && DateTimeOffset.TryParse(until, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var expires)
            && clock.GetUtcNow() + Skew < expires)
        {
            return access;
        }

        if (!tokens.TryGetValue("refresh_token", out var refresh))
        {
            throw new UpstreamFailureException("collab_ws_calendar_unreachable", "The calendar access expired: the account must be linked again.");
        }

        var fresh = await gateway.RefreshAsync(provider, refresh, cancellationToken).ConfigureAwait(false);
        identity.ProtectedTokens = vault.Merge(identity.ProtectedTokens, fresh);
        identities.Update(identity);
        return fresh["access_token"];
    }
}
