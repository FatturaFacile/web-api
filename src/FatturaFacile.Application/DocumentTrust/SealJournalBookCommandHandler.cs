// <copyright file="SealJournalBookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="SealJournalBookCommand"/>: the CSV of the journal book of the year is kept in a package of the class journal_book.</summary>
/// <param name="years">The fiscal years.</param>
/// <param name="sender">The mediator.</param>
/// <param name="writer">The seal writer.</param>
public sealed class SealJournalBookCommandHandler(IRepository<FiscalYear> years, ISender sender, PreservationSealWriter writer)
    : IRequestHandler<SealJournalBookCommand, PreservationSealDto>
{
    /// <inheritdoc/>
    public Task<PreservationSealDto> Handle(SealJournalBookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationSealDto> HandleCoreAsync(SealJournalBookCommand request, CancellationToken cancellationToken)
    {
        var year = await years.GetByIdAsync(request.FiscalYearId!.Value, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        var file = await sender.Send(new ExportJournalBookQuery { FiscalYearId = year.Id, From = request.From, To = request.To }, cancellationToken).ConfigureAwait(false);
        var from = request.From ?? year.StartDate;
        var to = request.To ?? year.EndDate;
        var sealFile = new PreservationSealFile(
            PreservationSourceTypes.JournalBook,
            year.Id,
            file.FileName,
            file.ContentType,
            file.Content,
            to,
            year.YearCode,
            CounterpartName: null);
        return await writer.SealAsync(
            new PreservationSealRequest(PreservationDocumentClasses.JournalBook, "Journal book " + year.YearCode, from, to, request.PackageId, request.FolderId, [sealFile]),
            cancellationToken).ConfigureAwait(false);
    }
}
