// <copyright file="LinkIdentityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="LinkIdentityCommand"/>.</summary>
/// <param name="linker">The personal account link.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LinkIdentityCommandHandler(WorkspaceIdentityLinker linker, IMapper mapper)
    : IRequestHandler<LinkIdentityCommand, WorkspaceIdentityDto>
{
    /// <inheritdoc/>
    public Task<WorkspaceIdentityDto> Handle(LinkIdentityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<WorkspaceIdentityDto> HandleCoreAsync(LinkIdentityInput input, CancellationToken cancellationToken)
    {
        var platform = WorkspacePlatforms.Parse(input.Platform) ?? throw CollaborationWorkspaceErrors.UnknownPlatform();
        var identity = await linker.LinkAsync(platform, input.Code!, input.State!, cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkspaceIdentityDto>(identity);
    }
}
