// <copyright file="ListCuRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ListCuRecordsQuery"/>.</summary>
/// <param name="records">The annual records.</param>
/// <param name="views">The presenter.</param>
/// <param name="clock">The clock.</param>
public sealed class ListCuRecordsQueryHandler(IRepository<CuAutonomousRecord> records, CuRecordViews views, IDateTimeProvider clock)
    : IRequestHandler<ListCuRecordsQuery, CuRecordListDto>
{
    /// <inheritdoc/>
    public Task<CuRecordListDto> Handle(ListCuRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CuRecordListDto> HandleCoreAsync(ListCuRecordsQuery request, CancellationToken cancellationToken)
    {
        var year = request.TaxYear ?? clock.UtcNow.Year;
        var rows = await records.ListAsync(r => r.TaxYear == year, cancellationToken).ConfigureAwait(false);
        var presented = await views.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
        return new CuRecordListDto(year, [.. presented.Select(p => p.Record)]);
    }
}
