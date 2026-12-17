// <copyright file="AddQualityEightDActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.EightD;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="AddQualityEightDActionCommand"/> through the tasks of quality maintenance.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="mediator">The mediator.</param>
public sealed class AddQualityEightDActionCommandHandler(QualityEightDBook book, ISender mediator)
    : IRequestHandler<AddQualityEightDActionCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(AddQualityEightDActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string TitleOf(string description) => description.Length <= 190 ? description : description[..190];

    private async Task<QualityEightDDto> HandleCoreAsync(AddQualityEightDActionCommand request, CancellationToken cancellationToken)
    {
        var kind = request.Kind.Value!;
        var description = request.Description.Value!;
        var adding = new AddEightDActionCommand
        {
            Id = request.Id,
            Discipline = new Optional<int?>(QualityEightDVocabulary.DisciplineOf(kind)),
            Type = new Optional<string?>(kind),
            Title = new Optional<string?>(TitleOf(description)),
            Description = new Optional<string?>(description),
            AssigneeId = request.AssigneeId,
            TargetDate = request.DueDate,
        };
        _ = await mediator.Send(adding, cancellationToken).ConfigureAwait(false);
        var report = await book.Reports.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
