// <copyright file="DeleteTagCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="DeleteTagCommand"/>.</summary>
/// <param name="tags">The tags.</param>
/// <param name="documentTags">The tags put on documents.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTagCommandHandler(IRepository<DmsTag> tags, IRepository<DmsDocumentTag> documentTags, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTagCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        var tag = await tags.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DmsTagErrors.NotFound();
        foreach (var row in await documentTags.ListAsync(t => t.TagId == tag.Id, cancellationToken).ConfigureAwait(false))
        {
            documentTags.Remove(row);
        }

        tags.Remove(tag);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
