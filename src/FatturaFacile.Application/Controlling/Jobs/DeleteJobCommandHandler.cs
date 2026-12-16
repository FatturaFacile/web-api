// <copyright file="DeleteJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Handles <see cref="DeleteJobCommand"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteJobCommandHandler(IRepository<ControllingJob> jobs, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteJobCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteJobCommand request, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.JobNotFound();
        jobs.Remove(job);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
