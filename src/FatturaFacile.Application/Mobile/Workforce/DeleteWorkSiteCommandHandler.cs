// <copyright file="DeleteWorkSiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Handles <see cref="DeleteWorkSiteCommand"/>: an unknown work site, or one of another company, is a 404.
/// </summary>
/// <param name="sites">The work sites.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkSiteCommandHandler(IRepository<WorkSite> sites, IUnitOfWork unitOfWork) : IRequestHandler<DeleteWorkSiteCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteWorkSiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteWorkSiteCommand request, CancellationToken cancellationToken)
    {
        var site = await sites.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("work_site", request.Id);
        sites.Remove(site);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
