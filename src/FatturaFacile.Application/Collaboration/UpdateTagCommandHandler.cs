// <copyright file="UpdateTagCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="UpdateTagCommand"/>.</summary>
/// <param name="catalog">The tags of the company.</param>
/// <param name="tags">The tags.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateTagCommandHandler(CollaborationTags catalog, IRepository<CollabTag> tags, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateTagCommand, CollabTagDto>
{
    /// <inheritdoc/>
    public Task<CollabTagDto> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollabTagDto> HandleCoreAsync(UpdateTagCommand request, CancellationToken cancellationToken)
    {
        var tag = await catalog.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        if (input.NameSent)
        {
            var name = input.Name!.Trim();
            await catalog.RequireFreeNameAsync(name, tag.Id, cancellationToken).ConfigureAwait(false);
            tag.Name = name;
        }

        if (input.ColorSent)
        {
            tag.Color = CollaborationText.NullIfBlank(input.Color);
        }

        tags.Update(tag);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CollabTagDto>(tag);
    }
}
