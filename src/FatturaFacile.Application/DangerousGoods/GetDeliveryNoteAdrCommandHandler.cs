// <copyright file="GetDeliveryNoteAdrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Evaluates a note.</summary>
/// <param name="service">The service dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class GetDeliveryNoteAdrCommandHandler(
    DeliveryNoteAdrService service,
    IUnitOfWork unitOfWork)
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
        var summary = await service.SummaryAsync(note.Id, cancellationToken).ConfigureAwait(false);
        var result = await service.EvaluateAsync(note, summary, request.Language, cancellationToken).ConfigureAwait(false);
        if (result.HasDangerousGoods)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return result;
    }
}
