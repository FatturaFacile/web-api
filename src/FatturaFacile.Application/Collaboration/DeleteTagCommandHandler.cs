// <copyright file="DeleteTagCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="DeleteTagCommand"/>.</summary>
/// <param name="catalog">The tags of the company.</param>
/// <param name="tags">The tags.</param>
/// <param name="links">The links.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTagCommandHandler(CollaborationTags catalog, IRepository<CollabTag> tags, IRepository<CollabTaggable> links, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTagCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var tag = await catalog.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        foreach (var link in await links.ListAsync(l => l.TagId == id, cancellationToken).ConfigureAwait(false))
        {
            links.Remove(link);
        }

        tags.Remove(tag);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
