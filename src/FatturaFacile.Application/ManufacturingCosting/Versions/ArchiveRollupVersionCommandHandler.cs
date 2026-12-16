// <copyright file="ArchiveRollupVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="ArchiveRollupVersionCommand"/>.</summary>
/// <param name="access">The approval rights.</param>
/// <param name="store">The versions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ArchiveRollupVersionCommandHandler(CostingApprovalAccess access, RollupVersionStore store, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ArchiveRollupVersionCommand, RollupVersionDto>
{
    /// <inheritdoc/>
    public Task<RollupVersionDto> Handle(ArchiveRollupVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RollupVersionDto> HandleCoreAsync(ArchiveRollupVersionCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var version = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(version.Status, CostingContract.FrozenActive, StringComparison.Ordinal))
        {
            throw CostingErrors.VersionNotFrozen(version.Code);
        }

        version.Status = CostingContract.Archived;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RollupVersionDto>(version);
    }
}
