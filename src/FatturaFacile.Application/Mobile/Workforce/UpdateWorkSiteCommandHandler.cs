// <copyright file="UpdateWorkSiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Handles <see cref="UpdateWorkSiteCommand"/>: an unknown work site, or one of another company, is a 404.
/// </summary>
/// <param name="sites">The work sites.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWorkSiteCommandHandler(IRepository<WorkSite> sites, IUnitOfWork unitOfWork) : IRequestHandler<UpdateWorkSiteCommand, WorkSiteDto>
{
    /// <inheritdoc/>
    public Task<WorkSiteDto> Handle(UpdateWorkSiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkSiteDto> HandleCoreAsync(UpdateWorkSiteCommand request, CancellationToken cancellationToken)
    {
        var site = await sites.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("work_site", request.Id);
        if (request.Name.HasValue)
        {
            site.Name = request.Name.Value!;
        }

        if (request.Latitude.HasValue)
        {
            site.Latitude = request.Latitude.Value!.Value;
        }

        if (request.Longitude.HasValue)
        {
            site.Longitude = request.Longitude.Value!.Value;
        }

        if (request.RadiusMeters.HasValue)
        {
            site.RadiusMeters = request.RadiusMeters.Value!.Value;
        }

        if (request.IsActive.HasValue)
        {
            site.IsActive = request.IsActive.Value!.Value;
        }

        sites.Update(site);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return WorkSiteDto.From(site);
    }
}
