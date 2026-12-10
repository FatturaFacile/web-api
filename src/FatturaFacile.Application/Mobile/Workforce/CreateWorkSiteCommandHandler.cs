// <copyright file="CreateWorkSiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Handles <see cref="CreateWorkSiteCommand"/>.
/// </summary>
/// <param name="sites">The work sites.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkSiteCommandHandler(IRepository<WorkSite> sites, IUnitOfWork unitOfWork) : IRequestHandler<CreateWorkSiteCommand, WorkSiteDto>
{
    /// <inheritdoc/>
    public Task<WorkSiteDto> Handle(CreateWorkSiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkSiteDto> HandleCoreAsync(CreateWorkSiteCommand request, CancellationToken cancellationToken)
    {
        var site = new WorkSite
        {
            Name = request.Name!,
            Latitude = request.Latitude!.Value,
            Longitude = request.Longitude!.Value,
            RadiusMeters = request.RadiusMeters ?? WorkSite.DefaultRadiusMeters,
            IsActive = request.IsActive ?? true,
        };
        await sites.AddAsync(site, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return WorkSiteDto.From(site);
    }
}
