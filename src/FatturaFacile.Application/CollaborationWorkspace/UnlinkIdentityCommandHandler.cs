// <copyright file="UnlinkIdentityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="UnlinkIdentityCommand"/>: the tokens and the calendars reached with them go too.</summary>
/// <param name="identities">The linked accounts.</param>
/// <param name="bindings">The calendar bindings.</param>
/// <param name="caller">The member and company of the request.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnlinkIdentityCommandHandler(
    IRepository<WorkspaceUserIdentity> identities,
    IRepository<CalendarSyncBinding> bindings,
    WorkspaceCaller caller,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UnlinkIdentityCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(UnlinkIdentityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Platform, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(string route, CancellationToken cancellationToken)
    {
        var platform = WorkspacePlatforms.Parse(route) ?? throw CollaborationWorkspaceErrors.UnknownPlatform();
        var userId = caller.GetUserId();
        var rows = await identities.ListAsync(i => i.UserId == userId && i.PlatformType == platform, cancellationToken).ConfigureAwait(false);
        foreach (var identity in rows)
        {
            identity.ProtectedTokens = null;
            identities.Remove(identity);
        }

        if (WorkspacePlatforms.CalendarProviderOf(platform) is { } provider)
        {
            foreach (var binding in await bindings.ListAsync(b => b.UserId == userId && b.Provider == provider, cancellationToken).ConfigureAwait(false))
            {
                binding.ProtectedDeltaToken = null;
                bindings.Remove(binding);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rows.Count > 0;
    }
}
