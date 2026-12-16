// <copyright file="PostDepreciationRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Handles <see cref="PostDepreciationRunCommand"/> (Laravel "DepreciationEngineService::postRunToGl").</summary>
/// <param name="runs">The depreciation runs.</param>
/// <param name="engine">The depreciation engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PostDepreciationRunCommandHandler(IRepository<DepreciationRun> runs, DepreciationEngine engine, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<PostDepreciationRunCommand, DepreciationRunDto>
{
    /// <inheritdoc/>
    public Task<DepreciationRunDto> Handle(PostDepreciationRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DepreciationRunDto> HandleCoreAsync(PostDepreciationRunCommand request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.DepreciationRunNotFound();
        await engine.PostToLedgerAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DepreciationRunDto>(run);
    }
}
