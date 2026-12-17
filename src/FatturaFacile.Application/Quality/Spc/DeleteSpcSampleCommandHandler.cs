// <copyright file="DeleteSpcSampleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="DeleteSpcSampleCommand"/>.</summary>
/// <param name="samples">The samples.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSpcSampleCommandHandler(IRepository<QualitySpcSample> samples, IUnitOfWork unitOfWork) : IRequestHandler<DeleteSpcSampleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSpcSampleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSpcSampleCommand request, CancellationToken cancellationToken)
    {
        var sample = await samples.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.SampleNotFound();
        samples.Remove(sample);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
