// <copyright file="CreateQmcNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Handles <see cref="CreateQmcNcrCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateQmcNcrCommandHandler(NcrBook book, IUnitOfWork unitOfWork) : IRequestHandler<CreateQmcNcrCommand, QmcNcrDto>
{
    /// <inheritdoc/>
    public Task<QmcNcrDto> Handle(CreateQmcNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcNcrDto> HandleCoreAsync(CreateQmcNcrCommand request, CancellationToken cancellationToken)
    {
        var records = book.Records;
        var record = new QualityNonconformity
        {
            Title = request.Title.Value!,
            Description = request.Description.Value,
            Source = request.Source.Value ?? "internal",
            Severity = request.Severity.Value ?? QualityVocabulary.Minor,
            OwnerId = request.OwnerId.Value,
            RootCause = request.RootCause.Value,
            ContainmentAction = request.ContainmentAction.Value,
            ProductId = request.ProductId.Value,
            LotNumber = request.LotNumber.Value,
            DueDate = request.DueDate.Value,
            DetectedAt = request.DetectedAt.Value ?? await records.TodayAsync(cancellationToken).ConfigureAwait(false),
            DetectedBy = records.UserId,
        };
        await records.RegisterAsync(record, cancellationToken).ConfigureAwait(false);

        var detail = new QmcNcrDetail { NcrId = record.Id, ExtendedStatus = request.ExtendedStatus.Value ?? QmcVocabulary.Open };
        NcrBook.Apply(detail, request);
        await book.SaveAsync(detail, isNew: true, cancellationToken).ConfigureAwait(false);
        var audit = new Dictionary<string, object?>(StringComparer.Ordinal) { ["source"] = record.Source };
        await records.Journal.AuditAsync("QMC_NCR_DETAILS_CREATED", record, audit, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record.Id, cancellationToken).ConfigureAwait(false);
    }
}
