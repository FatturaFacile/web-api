// <copyright file="CreateTagCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="CreateTagCommand"/>.</summary>
/// <param name="catalog">The tags of the company.</param>
/// <param name="tags">The tags.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateTagCommandHandler(CollaborationTags catalog, IRepository<CollabTag> tags, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateTagCommand, CollabTagDto>
{
    /// <inheritdoc/>
    public Task<CollabTagDto> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<CollabTagDto> HandleCoreAsync(CollabTagInput input, CancellationToken cancellationToken)
    {
        var name = input.Name!.Trim();
        await catalog.RequireFreeNameAsync(name, except: null, cancellationToken).ConfigureAwait(false);
        var tag = new CollabTag { Name = name, Color = CollaborationText.NullIfBlank(input.Color) };
        await tags.AddAsync(tag, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CollabTagDto>(tag);
    }
}
