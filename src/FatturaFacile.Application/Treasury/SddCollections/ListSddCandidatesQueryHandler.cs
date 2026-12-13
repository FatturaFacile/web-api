// <copyright file="ListSddCandidatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="ListSddCandidatesQuery"/>.</summary>
/// <param name="reader">The candidate reader.</param>
public sealed class ListSddCandidatesQueryHandler(SddCandidateReader reader) : IRequestHandler<ListSddCandidatesQuery, IReadOnlyList<SddCandidateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SddCandidateDto>> Handle(ListSddCandidatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SddCandidateDto>> HandleCoreAsync(ListSddCandidatesQuery request, CancellationToken cancellationToken)
    {
        var date = DateOnly.ParseExact(request.CollectionDate!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        Guid? customer = Guid.TryParse(request.CustomerId, out var parsed) ? parsed : null;
        var rows = await reader.ReadAsync(date, request.Scheme!, customer, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(r => new SddCandidateDto(
                r.Item.Id,
                r.Item.CustomerId,
                r.Item.DocumentNumber,
                r.Item.DueDate,
                r.Item.OpenAmount,
                r.Item.Currency,
                r.Mandate.Id,
                r.Mandate.MandateReference,
                r.Mandate.DebtorName,
                r.Mandate.NoticeDays,
                r.NoticeValid,
                r.Notice?.NotifiedAt)),
        ];
    }
}
