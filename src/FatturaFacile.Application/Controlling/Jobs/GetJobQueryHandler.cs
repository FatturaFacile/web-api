// <copyright file="GetJobQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Handles <see cref="GetJobQuery"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetJobQueryHandler(IRepository<ControllingJob> jobs, IMapper mapper)
    : IRequestHandler<GetJobQuery, JobDto>
{
    /// <inheritdoc/>
    public Task<JobDto> Handle(GetJobQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobDto> HandleCoreAsync(GetJobQuery request, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.JobNotFound();
        return mapper.Map<JobDto>(job);
    }
}
