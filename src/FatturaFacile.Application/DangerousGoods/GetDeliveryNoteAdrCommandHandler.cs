// <copyright file="GetDeliveryNoteAdrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Handles <see cref="GetDeliveryNoteAdrCommand"/>: the evaluation is recorded on the note when it carries dangerous goods.</summary>
/// <param name="service">The delivery note rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetDeliveryNoteAdrCommandHandler(DeliveryNoteAdrService service, IUnitOfWork unitOfWork)
    : IRequestHandler<GetDeliveryNoteAdrCommand, AdrEvaluationDto>
{
    /// <inheritdoc/>
    public Task<AdrEvaluationDto> Handle(GetDeliveryNoteAdrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdrEvaluationDto> HandleCoreAsync(GetDeliveryNoteAdrCommand request, CancellationToken cancellationToken)
    {
        var note = await service.FindAsync(request.DeliveryNoteId, cancellationToken).ConfigureAwait(false);
        var summary = await service.FindSummaryAsync(note.Id, cancellationToken).ConfigureAwait(false);
        var result = await service.EvaluateAsync(note, summary, request.Language, cancellationToken).ConfigureAwait(false);
        if (result.HasDangerousGoods)
        {
            await service.RecordAsync(note.Id, summary, result, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return result;
    }
}
