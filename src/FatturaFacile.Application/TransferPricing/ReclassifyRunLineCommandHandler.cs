// <copyright file="ReclassifyRunLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ReclassifyRunLineCommand"/>.</summary>
/// <param name="writer">The run writer.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReclassifyRunLineCommandHandler(RunWriter writer, RunViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<ReclassifyRunLineCommand, RunDetailDto>
{
    /// <inheritdoc/>
    public Task<RunDetailDto> Handle(ReclassifyRunLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDetailDto> HandleCoreAsync(ReclassifyRunLineCommand request, CancellationToken cancellationToken)
    {
        var run = await writer.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var change = request.Change;
        var replacement = new RunOverride(change.Classification!, change.Note!.Trim());
        await writer.RecalculateAsync(run, (change.SourceReferenceId!, replacement), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
