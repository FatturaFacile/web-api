// <copyright file="RetireInstrumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="RetireInstrumentCommand"/>.</summary>
/// <param name="book">The instrument book.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="journal">The journal.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetireInstrumentCommandHandler(InstrumentBook book, IRepository<QualityInstrument> instruments, NonconformityJournal journal, IUnitOfWork unitOfWork) : IRequestHandler<RetireInstrumentCommand, InstrumentDto>
{
    /// <inheritdoc/>
    public Task<InstrumentDto> Handle(RetireInstrumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InstrumentDto> HandleCoreAsync(RetireInstrumentCommand request, CancellationToken cancellationToken)
    {
        var instrument = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        instrument.Status = QualityVocabulary.RetiredStatus;
        instruments.Update(instrument);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = instrument.Status };
        await journal.AuditAsync("QMS_INSTRUMENT_RETIRED", nameof(QualityInstrument), instrument.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(instrument, cancellationToken).ConfigureAwait(false);
    }
}
