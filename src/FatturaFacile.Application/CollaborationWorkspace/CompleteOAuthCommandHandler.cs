// <copyright file="CompleteOAuthCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="CompleteOAuthCommand"/>.</summary>
/// <param name="caller">The member and company of the request.</param>
/// <param name="linker">The personal account link.</param>
/// <param name="connector">The workspace connection.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CompleteOAuthCommandHandler(
    WorkspaceCaller caller,
    WorkspaceIdentityLinker linker,
    WorkspaceConnector connector,
    IMapper mapper)
    : IRequestHandler<CompleteOAuthCommand, OAuthCompletionDto>
{
    /// <inheritdoc/>
    public Task<OAuthCompletionDto> Handle(CompleteOAuthCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OAuthCompletionDto> HandleCoreAsync(CompleteOAuthCommand request, CancellationToken cancellationToken)
    {
        var platform = WorkspacePlatforms.Parse(request.Platform) ?? throw CollaborationWorkspaceErrors.UnknownPlatform();
        var purpose = OAuthPurposes.Of(request.Input.Purpose);
        await caller.RequireAllowedAsync(purpose, cancellationToken).ConfigureAwait(false);
        var code = request.Input.Code!;
        var state = request.Input.State!;
        if (string.Equals(purpose, OAuthPurposes.Identity, StringComparison.Ordinal))
        {
            var identity = await linker.LinkAsync(platform, code, state, cancellationToken).ConfigureAwait(false);
            return new OAuthCompletionDto { Purpose = purpose, Identity = mapper.Map<WorkspaceIdentityDto>(identity) };
        }

        var integration = await connector.ConnectAsync(platform, code, state, cancellationToken).ConfigureAwait(false);
        return new OAuthCompletionDto { Purpose = purpose, Integration = mapper.Map<WorkspaceIntegrationDto>(integration) };
    }
}
