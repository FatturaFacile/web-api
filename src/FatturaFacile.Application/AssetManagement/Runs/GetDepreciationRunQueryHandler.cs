// <copyright file="GetDepreciationRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Handles <see cref="GetDepreciationRunQuery"/>.</summary>
/// <param name="runs">The depreciation runs.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetDepreciationRunQueryHandler(IRepository<DepreciationRun> runs, IMapper mapper)
    : IRequestHandler<GetDepreciationRunQuery, DepreciationRunDto>
{
    /// <inheritdoc/>
    public Task<DepreciationRunDto> Handle(GetDepreciationRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DepreciationRunDto> HandleCoreAsync(GetDepreciationRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.DepreciationRunNotFound();
        return mapper.Map<DepreciationRunDto>(run);
    }
}
