// <copyright file="BuildOAuthAuthorizeUrlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="BuildOAuthAuthorizeUrlCommand"/>.</summary>
/// <param name="urls">The consent addresses.</param>
/// <param name="states">The pending states.</param>
/// <param name="caller">The member and company of the request.</param>
public sealed class BuildOAuthAuthorizeUrlCommandHandler(WorkspaceAuthorizeUrls urls, WorkspaceStates states, WorkspaceCaller caller)
    : IRequestHandler<BuildOAuthAuthorizeUrlCommand, OAuthAuthorizeUrlDto>
{
    /// <inheritdoc/>
    public Task<OAuthAuthorizeUrlDto> Handle(BuildOAuthAuthorizeUrlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OAuthAuthorizeUrlDto> HandleCoreAsync(BuildOAuthAuthorizeUrlCommand request, CancellationToken cancellationToken)
    {
        var platform = WorkspacePlatforms.Parse(request.Platform) ?? throw CollaborationWorkspaceErrors.UnknownPlatform();
        var purpose = OAuthPurposes.Of(request.Purpose);
        await caller.RequireAllowedAsync(purpose, cancellationToken).ConfigureAwait(false);
        if (!urls.IsConfigured(platform))
        {
            throw CollaborationWorkspaceErrors.PlatformNotConfigured();
        }

        var (state, nonce) = states.Issue(platform, purpose);
        return new OAuthAuthorizeUrlDto
        {
            AuthorizeUrl = urls.Build(platform, purpose, state, nonce),
            State = state,
            RedirectUri = urls.RedirectUri,
        };
    }
}
