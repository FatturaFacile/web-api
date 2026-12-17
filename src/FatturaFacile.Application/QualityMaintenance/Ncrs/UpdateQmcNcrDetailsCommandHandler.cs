// <copyright file="UpdateQmcNcrDetailsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Handles <see cref="UpdateQmcNcrDetailsCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="records">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateQmcNcrDetailsCommandHandler(NcrBook book, IRepository<QualityNonconformity> records, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateQmcNcrDetailsCommand, QmcNcrDto>
{
    /// <inheritdoc/>
    public Task<QmcNcrDto> Handle(UpdateQmcNcrDetailsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcNcrDto> HandleCoreAsync(UpdateQmcNcrDetailsCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        record.Title = request.Title.Or(record.Title)!;
        record.Description = request.Description.Or(record.Description);
        record.Severity = request.Severity.Value ?? record.Severity;
        record.OwnerId = request.OwnerId.Or(record.OwnerId);
        record.RootCause = request.RootCause.Or(record.RootCause);
        record.ContainmentAction = request.ContainmentAction.Or(record.ContainmentAction);
        records.Update(record);

        var (detail, isNew) = await book.DetailOfAsync(record, cancellationToken).ConfigureAwait(false);
        NcrBook.Apply(detail, request);
        if (request.ExtendedStatus.Value is { } status)
        {
            await book.ApplyExtendedStatusAsync(record, detail, status, cancellationToken).ConfigureAwait(false);
        }

        await book.SaveAsync(detail, isNew, cancellationToken).ConfigureAwait(false);
        await book.Records.Journal.LogAsync(record, "updated", payload: null, from: null, to: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record.Id, cancellationToken).ConfigureAwait(false);
    }
}
