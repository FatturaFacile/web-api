// <copyright file="CreateCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="CreateCenterCommand"/>: the hierarchy rules are checked against the whole tree and the paths are refreshed.</summary>
/// <param name="centers">The centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCenterCommandHandler(IRepository<AnalyticalCenter> centers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateCenterCommand, CenterDto>
{
    /// <inheritdoc/>
    public Task<CenterDto> Handle(CreateCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CenterDto> HandleCoreAsync(CreateCenterCommand request, CancellationToken cancellationToken)
    {
        var existing = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var center = new AnalyticalCenter();
        CenterHierarchy.AssertValid(
            CenterTree.Map(existing),
            center.Id,
            new HierarchyNode(request.ParentId.Value, request.CenterType.Value!, request.ValidFrom.Value, request.ValidTo.Value));
        CenterRules.Apply(center, request);
        _ = CenterTree.RefreshPaths([.. existing, center]);
        await centers.AddAsync(center, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CenterDto>(center);
    }
}
