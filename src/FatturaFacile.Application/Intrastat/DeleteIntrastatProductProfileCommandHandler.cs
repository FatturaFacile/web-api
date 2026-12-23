// <copyright file="DeleteIntrastatProductProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="DeleteIntrastatProductProfileCommand"/>.</summary>
/// <param name="store">The profiles.</param>
/// <param name="profiles">The profiles, to remove one.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteIntrastatProductProfileCommandHandler(
    IntrastatProductProfileStore store,
    IRepository<IntrastatProductProfile> profiles,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIntrastatProductProfileCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteIntrastatProductProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteIntrastatProductProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await store.FindAsync(request.ProductId, cancellationToken).ConfigureAwait(false) ?? throw IntrastatErrors.ProductProfileNotFound();
        profiles.Remove(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
