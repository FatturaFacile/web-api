// <copyright file="CancelCapaActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="CancelCapaActionCommand"/>.</summary>
/// <param name="book">The actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelCapaActionCommandHandler(CapaBook book, IUnitOfWork unitOfWork) : IRequestHandler<CancelCapaActionCommand, CapaActionDto>
{
    /// <inheritdoc/>
    public Task<CapaActionDto> Handle(CancelCapaActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapaActionDto> HandleCoreAsync(CancelCapaActionCommand request, CancellationToken cancellationToken)
    {
        var action = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        _ = await book.MoveAsync(
            action,
            [QualityVocabulary.Open, QualityVocabulary.InProgress, QualityVocabulary.Completed, QualityVocabulary.Ineffective],
            QualityVocabulary.Cancelled,
            "QMS_CAPA_CANCELLED",
            cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
