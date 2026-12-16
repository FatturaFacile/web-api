// <copyright file="GetRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Handles <see cref="GetRunQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="trace">The trace loader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRunQueryHandler(IRepository<ApportionmentRun> runs, RunTrace trace, IMapper mapper)
    : IRequestHandler<GetRunQuery, RunDto>
{
    /// <inheritdoc/>
    public Task<RunDto> Handle(GetRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDto> HandleCoreAsync(GetRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.RunNotFound();
        return RunDtoFactory.Create(mapper, await trace.LoadAsync(run, cancellationToken).ConfigureAwait(false));
    }
}
