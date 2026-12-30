// <copyright file="DeleteIntercompanyPartyLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="DeleteIntercompanyPartyLinkCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="links">The party links.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteIntercompanyPartyLinkCommandHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyPartyLink> links,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIntercompanyPartyLinkCommand>
{
    /// <inheritdoc />
    public Task Handle(DeleteIntercompanyPartyLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteIntercompanyPartyLinkCommand request, CancellationToken cancellationToken)
    {
        var link = await links.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        _ = await scope.GetAsync(link.GroupId, cancellationToken).ConfigureAwait(false);
        links.Remove(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
