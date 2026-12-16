// <copyright file="CreateJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Handles <see cref="CreateJobCommand"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateJobCommandHandler(IRepository<ControllingJob> jobs, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateJobCommand, JobDto>
{
    /// <inheritdoc/>
    public Task<JobDto> Handle(CreateJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobDto> HandleCoreAsync(CreateJobCommand request, CancellationToken cancellationToken)
    {
        var job = new ControllingJob();
        JobRules.Apply(job, request);
        await jobs.AddAsync(job, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<JobDto>(job);
    }
}
