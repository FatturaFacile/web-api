// <copyright file="DisconnectIntegrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>
/// Handles <see cref="DisconnectIntegrationCommand"/>: the tokens are erased, the links and calendars that depended on the
/// workspace are removed and the cards still waiting are closed; the approvals stay open in the ERP.
/// </summary>
/// <param name="workspaces">The connected workspaces.</param>
/// <param name="integrations">The integrations.</param>
/// <param name="identities">The linked accounts.</param>
/// <param name="bindings">The calendar bindings.</param>
/// <param name="cards">The approval cards.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DisconnectIntegrationCommandHandler(
    WorkspaceIntegrations workspaces,
    IRepository<WorkspaceIntegration> integrations,
    IRepository<WorkspaceUserIdentity> identities,
    IRepository<CalendarSyncBinding> bindings,
    IRepository<ApprovalCardDelivery> cards,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DisconnectIntegrationCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DisconnectIntegrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var integration = await workspaces.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var platform = integration.PlatformType;
        integration.ProtectedTokens = null;
        integration.IsActive = false;
        integrations.Remove(integration);

        foreach (var card in await cards.ListAsync(c => c.PlatformType == platform && c.CardState == ApprovalCardStates.PendingAction, cancellationToken).ConfigureAwait(false))
        {
            card.CardState = ApprovalCardStates.Expired;
            cards.Update(card);
        }

        foreach (var identity in await identities.ListAsync(i => i.PlatformType == platform, cancellationToken).ConfigureAwait(false))
        {
            identity.ProtectedTokens = null;
            identities.Remove(identity);
        }

        if (WorkspacePlatforms.CalendarProviderOf(platform) is { } provider)
        {
            foreach (var binding in await bindings.ListAsync(b => b.Provider == provider, cancellationToken).ConfigureAwait(false))
            {
                binding.ProtectedDeltaToken = null;
                bindings.Remove(binding);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
