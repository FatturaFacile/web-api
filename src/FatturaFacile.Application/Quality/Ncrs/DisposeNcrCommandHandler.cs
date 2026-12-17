// <copyright file="DisposeNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Procedures;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="DisposeNcrCommand"/>.</summary>
/// <param name="book">The NCR book.</param>
/// <param name="approver">The sign-off check.</param>
/// <param name="holds">The quarantine.</param>
/// <param name="documents">The documents of the dispositions.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DisposeNcrCommandHandler(
    NcrBook book,
    ProcedureApproverAccess approver,
    NcrHolds holds,
    NcrDocuments documents,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<DisposeNcrCommand, NcrDto>
{
    /// <inheritdoc />
    public Task<NcrDto> Handle(DisposeNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NcrDto> HandleCoreAsync(DisposeNcrCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await approver.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        if (!QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal)
            || !string.Equals(record.Disposition, NcrVocabulary.PendingDisposition, StringComparison.Ordinal))
        {
            throw InspectionErrors.NcrAlreadyDispositioned();
        }

        var disposition = request.Disposition.Value!;
        NcrBook.ApplyCosts(record, request);
        switch (disposition)
        {
            case NcrVocabulary.UseAsIs:
                record.ConcessionGranted = true;
                await holds.ReleaseAsync(record, request.DispositionNotes.Value!, cancellationToken).ConfigureAwait(false);
                break;
            case NcrVocabulary.Rework:
                record.ReworkOrderId = await documents.ReworkAsync(record, cancellationToken).ConfigureAwait(false);
                break;
            case NcrVocabulary.Scrap:
                record.ScrapWriteoffId = await documents.ScrapAsync(record, cancellationToken).ConfigureAwait(false);
                if (request.ScrapCost.Value is null && record.ScrapCost == 0m)
                {
                    record.ScrapCost = Math.Round(record.AffectedQuantity.GetValueOrDefault() * record.UnitCost, 2, MidpointRounding.AwayFromZero);
                    NcrBook.Total(record);
                }

                break;
            default:
                record.SupplierReturnId = await documents.ReturnAsync(record, cancellationToken).ConfigureAwait(false);
                break;
        }

        record.Disposition = disposition;
        record.DispositionNotes = request.DispositionNotes.Value;
        record.DispositionedAt = clock.UtcNow;
        record.DispositionedBy = currentUser.UserId;
        await book.RecordAsync(record, "dispositioned", "QI_NCR_DISPOSITIONED", cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(record);
    }
}
