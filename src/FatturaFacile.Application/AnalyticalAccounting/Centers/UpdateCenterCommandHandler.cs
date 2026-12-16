// <copyright file="UpdateCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="UpdateCenterCommand"/>: the hierarchy rules are checked on the merged values and the paths are refreshed.</summary>
/// <param name="centers">The centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCenterCommandHandler(IRepository<AnalyticalCenter> centers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCenterCommand, CenterDto>
{
    /// <inheritdoc/>
    public Task<CenterDto> Handle(UpdateCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CenterDto> HandleCoreAsync(UpdateCenterCommand request, CancellationToken cancellationToken)
    {
        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var center = all.FirstOrDefault(c => c.Id == request.Id) ?? throw AnalyticalErrors.CenterNotFound();
        CenterHierarchy.AssertValid(
            CenterTree.Map(all),
            center.Id,
            new HierarchyNode(
                request.ParentId.HasValue ? request.ParentId.Value : center.ParentId,
                request.CenterType.HasValue ? request.CenterType.Value! : center.CenterType,
                request.ValidFrom.HasValue ? request.ValidFrom.Value : center.ValidFrom,
                request.ValidTo.HasValue ? request.ValidTo.Value : center.ValidTo));
        CenterRules.Apply(center, request);
        var changed = CenterTree.RefreshPaths(all);
        centers.Update(center);
        foreach (var other in changed.Where(c => c.Id != center.Id))
        {
            centers.Update(other);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CenterDto>(center);
    }
}
