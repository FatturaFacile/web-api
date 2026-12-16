// <copyright file="UpdateJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Handles <see cref="UpdateJobCommand"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateJobCommandHandler(IRepository<ControllingJob> jobs, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateJobCommand, JobDto>
{
    /// <inheritdoc/>
    public Task<JobDto> Handle(UpdateJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobDto> HandleCoreAsync(UpdateJobCommand request, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.JobNotFound();
        JobRules.Apply(job, request);
        jobs.Update(job);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<JobDto>(job);
    }
}
