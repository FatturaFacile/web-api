// <copyright file="ReverseEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Handles <see cref="ReverseEntryCommand"/>.</summary>
/// <param name="entries">The entries.</param>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReverseEntryCommandHandler(IRepository<AnalyticalEntry> entries, IRepository<AnalyticalEntryLine> entryLines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ReverseEntryCommand, EntryDto>
{
    /// <inheritdoc/>
    public Task<EntryDto> Handle(ReverseEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EntryDto> HandleCoreAsync(ReverseEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.EntryNotFound();
        if (entry.IsReversed || string.Equals(entry.EntryType, AnalyticalEntryTypes.Reversal, StringComparison.Ordinal))
        {
            throw AnalyticalErrors.AlreadyReversed();
        }

        if (string.Equals(entry.EntryType, AnalyticalEntryTypes.StepDownApportionment, StringComparison.Ordinal))
        {
            throw AnalyticalErrors.ApportionmentEntry();
        }

        var original = await entryLines.ListAsync(l => l.AnalyticalEntryId == entry.Id, cancellationToken).ConfigureAwait(false);
        var (reversal, mirrored) = EntryMirror.Reverse(entry, original, request.Reason.Value);
        await entries.AddAsync(reversal, cancellationToken).ConfigureAwait(false);
        foreach (var line in mirrored)
        {
            await entryLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        entries.Update(entry);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return EntryDtoFactory.Create(mapper, reversal, mirrored);
    }
}
