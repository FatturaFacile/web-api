// <copyright file="RecalculateRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="RecalculateRunCommand"/>.</summary>
/// <param name="writer">The run writer.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecalculateRunCommandHandler(RunWriter writer, RunViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<RecalculateRunCommand, RunDetailDto>
{
    /// <inheritdoc/>
    public Task<RunDetailDto> Handle(RecalculateRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDetailDto> HandleCoreAsync(RecalculateRunCommand request, CancellationToken cancellationToken)
    {
        var run = await writer.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await writer.RecalculateAsync(run, change: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
