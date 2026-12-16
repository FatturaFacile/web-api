// <copyright file="DeactivateCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="DeactivateCenterCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DeactivateCenterCommandHandler(IRepository<AnalyticalCenter> centers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<DeactivateCenterCommand, CenterDto>
{
    /// <inheritdoc/>
    public Task<CenterDto> Handle(DeactivateCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CenterDto> HandleCoreAsync(DeactivateCenterCommand request, CancellationToken cancellationToken)
    {
        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var center = all.FirstOrDefault(c => c.Id == request.Id) ?? throw AnalyticalErrors.CenterNotFound();
        HashSet<Guid> ids = [center.Id];
        if (request.WithDescendants)
        {
            ids.UnionWith(CenterHierarchy.DescendantIds(CenterTree.Map(all), center.Id));
        }

        foreach (var target in all.Where(c => ids.Contains(c.Id)))
        {
            target.IsActive = false;
            centers.Update(target);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CenterDto>(center);
    }
}
