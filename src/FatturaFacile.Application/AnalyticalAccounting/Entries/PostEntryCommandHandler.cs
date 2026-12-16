// <copyright file="PostEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Handles <see cref="PostEntryCommand"/>.</summary>
/// <param name="entries">The entries.</param>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="rules">The derivation rules.</param>
/// <param name="centers">The centers.</param>
/// <param name="consolidated">The consolidated periods.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PostEntryCommandHandler(
    IRepository<AnalyticalEntry> entries,
    IRepository<AnalyticalEntryLine> entryLines,
    IRepository<AnalyticalDerivationRule> rules,
    IRepository<AnalyticalCenter> centers,
    ConsolidatedPeriods consolidated,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<PostEntryCommand, EntryDto>
{
    /// <inheritdoc/>
    public Task<EntryDto> Handle(PostEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EntryDto> HandleCoreAsync(PostEntryCommand request, CancellationToken cancellationToken)
    {
        var date = request.PostingDate.Value!.Value;
        var periodKey = date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        if (await consolidated.IsConsolidatedAsync(periodKey, cancellationToken).ConfigureAwait(false))
        {
            throw AnalyticalErrors.PeriodConsolidated(periodKey);
        }

        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        var known = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var entry = new AnalyticalEntry
        {
            EntryType = AnalyticalEntryTypes.ManualAdjustment,
            PostingDate = date,
            PeriodKey = periodKey,
            Currency = request.Currency.Value ?? "EUR",
            Description = request.Description.Value,
            SourceType = AnalyticalEntryTypes.ManualSource,
            GlJournalEntryId = request.GlJournalEntryId.Value,
            InvoiceId = request.InvoiceId.Value,
        };
        var lines = EntryLineBuilder.Build(entry, request.Lines.Value!, active, known.ToDictionary(c => c.Id));
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            await entryLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return EntryDtoFactory.Create(mapper, entry, lines);
    }
}
