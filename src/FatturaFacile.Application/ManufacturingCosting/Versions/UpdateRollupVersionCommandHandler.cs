// <copyright file="UpdateRollupVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="UpdateRollupVersionCommand"/>.</summary>
/// <param name="store">The versions.</param>
/// <param name="runner">The calculation.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateRollupVersionCommandHandler(RollupVersionStore store, RollupRunner runner, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateRollupVersionCommand, RollupVersionDto>
{
    /// <inheritdoc/>
    public Task<RollupVersionDto> Handle(UpdateRollupVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RollupVersionDto> HandleCoreAsync(UpdateRollupVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(version.Status, CostingContract.Simulated, StringComparison.Ordinal))
        {
            throw CostingErrors.VersionFrozen(version.Code);
        }

        RollupVersionRules.Apply(version, request);
        await runner.RunAsync(version, ClmValidation.ParseUuids(request.ItemIds.Value), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RollupVersionDto>(version);
    }
}
