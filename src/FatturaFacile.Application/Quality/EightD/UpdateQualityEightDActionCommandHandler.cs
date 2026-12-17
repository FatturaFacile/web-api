// <copyright file="UpdateQualityEightDActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.QualityMaintenance;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="UpdateQualityEightDActionCommand"/> through the tasks of quality maintenance.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="mediator">The mediator.</param>
public sealed class UpdateQualityEightDActionCommandHandler(QualityEightDBook book, ISender mediator)
    : IRequestHandler<UpdateQualityEightDActionCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(UpdateQualityEightDActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string TitleOf(string description) => description.Length <= 190 ? description : description[..190];

    private async Task<QualityEightDDto> HandleCoreAsync(UpdateQualityEightDActionCommand request, CancellationToken cancellationToken)
    {
        var status = request.Status.Value;
        var changing = new UpdateEightDActionCommand
        {
            Id = request.Id,
            ActionId = request.ActionId,
            Title = request.Description.Value is { } description ? new Optional<string?>(TitleOf(description)) : default,
            Description = request.Description,
            AssigneeId = request.AssigneeId,
            TargetDate = request.DueDate,
            EvidenceNotes = request.EvidenceNotes,
            Status = string.Equals(status, QmcVocabulary.InProgress, StringComparison.Ordinal) || string.Equals(status, QmcVocabulary.Cancelled, StringComparison.Ordinal) ? request.Status : default,
        };
        _ = await mediator.Send(changing, cancellationToken).ConfigureAwait(false);
        if (string.Equals(status, QualityEightDVocabulary.Completed, StringComparison.Ordinal))
        {
            var completing = new CompleteEightDActionCommand { Id = request.Id, ActionId = request.ActionId, EvidenceNotes = request.EvidenceNotes };
            _ = await mediator.Send(completing, cancellationToken).ConfigureAwait(false);
        }

        var report = await book.Reports.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
